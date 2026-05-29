using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.ConfirmProcess.Contracts;
using PayTrakWeb.Business.ConfirmProcess.Models;
using PayTrakWeb.Business.OperationalAuthority;
using PayTrakWeb.Business.Reconciliation.Contracts;
using PayTrakWeb.Business.Reconciliation.Models;
using PayTrakWeb.Business.Reconciliation.Queries;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.ConfirmProcess;
using PayTrakWeb.Data.Models.ConfirmProcess;

namespace PayTrakWeb.Business.ConfirmProcess.Services;

public sealed class ConfirmProcessWorkflowService : IConfirmProcessWorkflowService
{
    private readonly IConfirmProcessRepository _repository;
    private readonly IReconciliationQueryService _reconciliationQueryService;
    private readonly ILogger<ConfirmProcessWorkflowService> _logger;

    public ConfirmProcessWorkflowService(
        IConfirmProcessRepository repository,
        IReconciliationQueryService reconciliationQueryService,
        ILogger<ConfirmProcessWorkflowService> logger)
    {
        _repository = repository;
        _reconciliationQueryService = reconciliationQueryService;
        _logger = logger;
    }

    public async Task<ConfirmProcessValidationResult> ValidateAsync(
        ConfirmProcessContext context,
        CancellationToken cancellationToken = default)
    {
        ValidateContext(context);

        var record = Map(context);
        var readiness = await _repository.GetReadinessSummaryAsync(record, cancellationToken).ConfigureAwait(false);
        var summary = Map(readiness);
        var blockingIssues = new List<string>();
        var warnings = new List<string>();

        if (!readiness.PayGroupExists)
        {
            blockingIssues.Add("Selected pay group was not found.");
        }

        if (readiness.WageFromDate == DateTime.MinValue || readiness.WageToDate == DateTime.MinValue)
        {
            blockingIssues.Add("Selected pay group does not have a valid wage period.");
        }

        if (readiness.FinancialYearStartDate == DateTime.MinValue || readiness.FinancialYearEndDate == DateTime.MinValue)
        {
            blockingIssues.Add("Active financial year is not configured.");
        }

        summary.WagePeriodMatches = IsWagePeriodMatch(context, summary);
        if (!summary.WagePeriodMatches)
        {
            blockingIssues.Add("Requested wage month/year does not match the current pay group wage period.");
        }

        if (readiness.TemporaryPayrollRows <= 0)
        {
            blockingIssues.Add("Temporary payroll rows are not available for this pay group and wage period.");
        }

        if (readiness.TemporaryTaxRows <= 0)
        {
            blockingIssues.Add("Temporary tax rows are not available for this pay group and wage period.");
        }

        if (readiness.NotProcessedEmployeeCount > 0)
        {
            warnings.Add($"{readiness.NotProcessedEmployeeCount} active employee(s) do not have temporary payroll rows.");
        }

        if (readiness.ExistingFinalPayrollRows > 0)
        {
            warnings.Add("Final payroll rows already exist for this period and will be replaced by the confirm process.");
        }

        if (readiness.ExistingFinalTaxRows > 0)
        {
            warnings.Add("Final tax rows already exist for this period and will be replaced by the confirm process.");
        }

        if (blockingIssues.Count == 0)
        {
            await PopulateReconciliationCountsAsync(context, summary, cancellationToken).ConfigureAwait(false);
            if (!summary.HasReconciliationData)
            {
                warnings.Add("Reconciliation projections returned no normalized rows for the selected pay group and period.");
            }
        }

        return new ConfirmProcessValidationResult
        {
            CanConfirm = blockingIssues.Count == 0,
            BlockingIssues = blockingIssues,
            Warnings = warnings,
            Summary = summary
        };
    }

    public async Task<ConfirmProcessExecutionResult> ConfirmAsync(
        ConfirmProcessContext context,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateAsync(context, cancellationToken).ConfigureAwait(false);
        var confirmedOn = DateTime.UtcNow;

        if (!validation.CanConfirm)
        {
            await TryWriteAuditAsync(context, validation, false, "Confirm blocked by readiness validation.", cancellationToken).ConfigureAwait(false);
            return new ConfirmProcessExecutionResult
            {
                Success = false,
                Message = "Confirm process blocked by readiness validation.",
                ConfirmedOn = confirmedOn,
                ConfirmedBy = context.UserName,
                Validation = validation
            };
        }

        var audit = BuildAudit(context, validation, true, "Confirm process completed successfully.");
        try
        {
            await _repository.ExecuteConfirmAsync(
                Map(context),
                Map(validation.Summary),
                audit,
                cancellationToken).ConfigureAwait(false);

            _logger.LogInformation(
                "Confirm process completed PayGroupId={PayGroupId} WageMonth={WageMonth} WageYear={WageYear} User={UserName}",
                context.PayGroupId,
                context.WageMonth,
                context.WageYear,
                context.UserName);

            return new ConfirmProcessExecutionResult
            {
                Success = true,
                Message = "Confirm process completed successfully.",
                ConfirmedOn = confirmedOn,
                ConfirmedBy = context.UserName,
                Validation = validation
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Confirm process failed PayGroupId={PayGroupId}", context.PayGroupId);
            await TryWriteAuditAsync(context, validation, false, ex.Message, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private async Task PopulateReconciliationCountsAsync(
        ConfirmProcessContext context,
        ConfirmReadinessSummary summary,
        CancellationToken cancellationToken)
    {
        var gross = await CountVarianceRowsAsync(ReconciliationWorkspaceType.GrossVariance, context, cancellationToken).ConfigureAwait(false);
        var component = await CountVarianceRowsAsync(ReconciliationWorkspaceType.ComponentVariance, context, cancellationToken).ConfigureAwait(false);
        var tax = await CountVarianceRowsAsync(ReconciliationWorkspaceType.TaxVariance, context, cancellationToken).ConfigureAwait(false);

        summary.GrossVarianceCount = gross.TotalRows;
        summary.ComponentVarianceCount = component.TotalRows;
        summary.TaxVarianceCount = tax.TotalRows;
        summary.HasReconciliationData = gross.NormalizedRows > 0 || component.NormalizedRows > 0 || tax.NormalizedRows > 0;
    }

    private async Task<(int TotalRows, int NormalizedRows)> CountVarianceRowsAsync(
        ReconciliationWorkspaceType workspaceType,
        ConfirmProcessContext context,
        CancellationToken cancellationToken)
    {
        var result = await _reconciliationQueryService.QueryAsync(new ReconciliationQuery
        {
            WorkspaceType = workspaceType,
            PayGroupId = context.PayGroupId,
            WageMonth = context.WageMonth,
            WageYear = context.WageYear,
            ExcludeZeroVariance = true,
            PageNumber = 1,
            PageSize = 1
        }, cancellationToken).ConfigureAwait(false);

        return (result.TotalRows, _reconciliationQueryService.LastDiagnostics.NormalizedRows);
    }

    private async Task TryWriteAuditAsync(
        ConfirmProcessContext context,
        ConfirmProcessValidationResult validation,
        bool success,
        string details,
        CancellationToken cancellationToken)
    {
        if (validation.Summary.WageFromDate == DateTime.MinValue || validation.Summary.WageToDate == DateTime.MinValue)
        {
            return;
        }

        try
        {
            await _repository.WriteAuditAsync(BuildAudit(context, validation, success, details), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to write confirm process audit for pay group {PayGroupId}", context.PayGroupId);
        }
    }

    private static ConfirmProcessAuditRecord BuildAudit(
        ConfirmProcessContext context,
        ConfirmProcessValidationResult validation,
        bool success,
        string details)
    {
        return new ConfirmProcessAuditRecord
        {
            OperationId = Guid.NewGuid(),
            PayGroupId = context.PayGroupId,
            WageMonth = context.WageMonth,
            WageYear = context.WageYear,
            WagePeriodStartDate = validation.Summary.WageFromDate,
            WagePeriodEndDate = validation.Summary.WageToDate,
            ActionName = success
                ? OperationalAuthorityActionNames.ConfirmCompleted
                : OperationalAuthorityActionNames.ConfirmBlocked,
            ActionBy = context.UserName.Trim(),
            Success = success,
            Details = BuildAuditDetails(validation, details),
            GrossVarianceCount = validation.Summary.GrossVarianceCount,
            ComponentVarianceCount = validation.Summary.ComponentVarianceCount,
            TaxVarianceCount = validation.Summary.TaxVarianceCount
        };
    }

    private static string BuildAuditDetails(ConfirmProcessValidationResult validation, string details)
    {
        var issues = validation.BlockingIssues.Count == 0 ? "None" : string.Join(" | ", validation.BlockingIssues);
        var warnings = validation.Warnings.Count == 0 ? "None" : string.Join(" | ", validation.Warnings);
        return $"{details} BlockingIssues={issues}; Warnings={warnings}";
    }

    private static void ValidateContext(ConfirmProcessContext context)
    {
        if (context.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group before loading confirm readiness.");
        }

        if (context.WageMonth is < 0 or > 12)
        {
            throw new AppException("Wage month must be between 1 and 12.");
        }

        if (context.WageYear < 0)
        {
            throw new AppException("Wage year is invalid.");
        }

        if (string.IsNullOrWhiteSpace(context.UserName))
        {
            throw new AppException("User context is required for confirm process authority.");
        }
    }

    private static bool IsWagePeriodMatch(ConfirmProcessContext context, ConfirmReadinessSummary summary)
    {
        if (context.WageMonth == 0 || context.WageYear == 0 || summary.WageFromDate == DateTime.MinValue)
        {
            return true;
        }

        return summary.WageFromDate.Month == context.WageMonth && summary.WageFromDate.Year == context.WageYear;
    }

    private static ConfirmProcessContextRecord Map(ConfirmProcessContext context)
    {
        return new ConfirmProcessContextRecord
        {
            CompanyId = context.CompanyId,
            PayGroupId = context.PayGroupId,
            WageMonth = context.WageMonth,
            WageYear = context.WageYear,
            UserName = context.UserName
        };
    }

    private static ConfirmReadinessSummary Map(ConfirmReadinessSummaryRecord record)
    {
        return new ConfirmReadinessSummary
        {
            PayGroupName = record.PayGroupName,
            PayGroupShortName = record.PayGroupShortName,
            WageFromDate = record.WageFromDate,
            WageToDate = record.WageToDate,
            FinancialYearStartDate = record.FinancialYearStartDate,
            FinancialYearEndDate = record.FinancialYearEndDate,
            ActiveEmployeeCount = record.ActiveEmployeeCount,
            TemporaryPayrollRows = record.TemporaryPayrollRows,
            TemporaryTaxRows = record.TemporaryTaxRows,
            ExistingFinalPayrollRows = record.ExistingFinalPayrollRows,
            ExistingFinalTaxRows = record.ExistingFinalTaxRows,
            NotProcessedEmployeeCount = record.NotProcessedEmployeeCount,
            HasTemporaryPayroll = record.TemporaryPayrollRows > 0,
            HasTemporaryTax = record.TemporaryTaxRows > 0
        };
    }

    private static ConfirmReadinessSummaryRecord Map(ConfirmReadinessSummary summary)
    {
        return new ConfirmReadinessSummaryRecord
        {
            PayGroupExists = true,
            PayGroupName = summary.PayGroupName,
            PayGroupShortName = summary.PayGroupShortName,
            WageFromDate = summary.WageFromDate,
            WageToDate = summary.WageToDate,
            FinancialYearStartDate = summary.FinancialYearStartDate,
            FinancialYearEndDate = summary.FinancialYearEndDate,
            ActiveEmployeeCount = summary.ActiveEmployeeCount,
            TemporaryPayrollRows = summary.TemporaryPayrollRows,
            TemporaryTaxRows = summary.TemporaryTaxRows,
            ExistingFinalPayrollRows = summary.ExistingFinalPayrollRows,
            ExistingFinalTaxRows = summary.ExistingFinalTaxRows,
            NotProcessedEmployeeCount = summary.NotProcessedEmployeeCount
        };
    }
}
