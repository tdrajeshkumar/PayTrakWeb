using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.OperationalAuthority;
using PayTrakWeb.Business.RevokeProcess.Contracts;
using PayTrakWeb.Business.RevokeProcess.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.RevokeProcess;
using PayTrakWeb.Data.Models.RevokeProcess;

namespace PayTrakWeb.Business.RevokeProcess.Services;

public sealed class RevokeProcessWorkflowService : IRevokeProcessWorkflowService
{
    private readonly IRevokeProcessRepository _repository;
    private readonly ILogger<RevokeProcessWorkflowService> _logger;

    public RevokeProcessWorkflowService(
        IRevokeProcessRepository repository,
        ILogger<RevokeProcessWorkflowService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<RevokeProcessValidationResult> ValidateAsync(
        RevokeProcessContext context,
        CancellationToken cancellationToken = default)
    {
        ValidateContext(context, requireReason: false);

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
            blockingIssues.Add("Selected pay group does not have a valid current wage period.");
        }

        if (readiness.FinancialYearStartDate == DateTime.MinValue || readiness.FinancialYearEndDate == DateTime.MinValue)
        {
            blockingIssues.Add("Active financial year is not configured.");
        }

        summary.WagePeriodMatches = IsCurrentWagePeriodMatch(context, summary);
        if (!summary.WagePeriodMatches)
        {
            blockingIssues.Add("Requested wage month/year does not match the current pay group period to be reopened.");
        }

        if (readiness.FinalPayrollRowCount <= 0)
        {
            blockingIssues.Add("Final payroll rows are not available for the period that would be reopened.");
        }

        if (readiness.FinalTaxRowCount <= 0)
        {
            blockingIssues.Add("Final tax rows are not available for the period that would be reopened.");
        }

        summary.PeriodAlreadyReopened = readiness.TemporaryPayrollRowCount > 0 || readiness.TemporaryTaxRowCount > 0;
        if (summary.PeriodAlreadyReopened)
        {
            blockingIssues.Add("The target finalized period already has temporary payroll or tax rows and appears to be reopened.");
        }

        if (readiness.FinalPayrollRowCount != readiness.FinalTaxRowCount)
        {
            warnings.Add("Final payroll and final tax row counts do not match.");
        }

        return new RevokeProcessValidationResult
        {
            CanRevoke = blockingIssues.Count == 0,
            BlockingIssues = blockingIssues,
            Warnings = warnings,
            Summary = summary
        };
    }

    public async Task<RevokeProcessExecutionResult> RevokeAsync(
        RevokeProcessContext context,
        CancellationToken cancellationToken = default)
    {
        ValidateContext(context, requireReason: true);

        var validation = await ValidateAsync(context, cancellationToken).ConfigureAwait(false);
        var revokedOn = DateTime.UtcNow;

        if (!validation.CanRevoke)
        {
            await TryWriteAuditAsync(context, validation, false, "Payroll reopen blocked by readiness validation.", cancellationToken).ConfigureAwait(false);
            return new RevokeProcessExecutionResult
            {
                Success = false,
                Message = "Payroll reopen blocked by readiness validation.",
                RevokedOn = revokedOn,
                RevokedBy = context.UserName,
                Validation = validation
            };
        }

        var audit = BuildAudit(context, validation, true, "Finalized payroll period reopened into temporary operational state.");
        try
        {
            await _repository.ExecuteReopenAsync(Map(context), Map(validation.Summary), audit, cancellationToken).ConfigureAwait(false);

            _logger.LogInformation(
                "Payroll period reopened PayGroupId={PayGroupId} WageMonth={WageMonth} WageYear={WageYear} User={UserName}",
                context.PayGroupId,
                context.WageMonth,
                context.WageYear,
                context.UserName);

            return new RevokeProcessExecutionResult
            {
                Success = true,
                Message = "Finalized payroll period reopened into temporary operational state.",
                RevokedOn = revokedOn,
                RevokedBy = context.UserName,
                Validation = validation
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll reopen failed PayGroupId={PayGroupId}", context.PayGroupId);
            await TryWriteAuditAsync(context, validation, false, ex.Message, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private async Task TryWriteAuditAsync(
        RevokeProcessContext context,
        RevokeProcessValidationResult validation,
        bool success,
        string details,
        CancellationToken cancellationToken)
    {
        if (validation.Summary.WageFromDate == DateTime.MinValue || validation.Summary.ReopenWageFromDate == DateTime.MinValue)
        {
            return;
        }

        try
        {
            await _repository.WriteAuditAsync(BuildAudit(context, validation, success, details), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to write payroll reopen audit for pay group {PayGroupId}", context.PayGroupId);
        }
    }

    private static RevokeProcessAuditRecord BuildAudit(
        RevokeProcessContext context,
        RevokeProcessValidationResult validation,
        bool success,
        string details)
    {
        return new RevokeProcessAuditRecord
        {
            OperationId = Guid.NewGuid(),
            PayGroupId = context.PayGroupId,
            WageMonth = context.WageMonth,
            WageYear = context.WageYear,
            CurrentWagePeriodStartDate = validation.Summary.WageFromDate,
            CurrentWagePeriodEndDate = validation.Summary.WageToDate,
            ReopenedWagePeriodStartDate = validation.Summary.ReopenWageFromDate,
            ReopenedWagePeriodEndDate = validation.Summary.ReopenWageToDate,
            ActionName = success
                ? OperationalAuthorityActionNames.PayrollReopened
                : OperationalAuthorityActionNames.PayrollReopenBlocked,
            ActionBy = context.UserName.Trim(),
            RevokeReason = context.RevokeReason.Trim(),
            Success = success,
            Details = BuildAuditDetails(validation, details),
            FinalPayrollRowCount = validation.Summary.FinalPayrollRowCount,
            FinalTaxRowCount = validation.Summary.FinalTaxRowCount
        };
    }

    private static string BuildAuditDetails(RevokeProcessValidationResult validation, string details)
    {
        var issues = validation.BlockingIssues.Count == 0 ? "None" : string.Join(" | ", validation.BlockingIssues);
        var warnings = validation.Warnings.Count == 0 ? "None" : string.Join(" | ", validation.Warnings);
        return $"{details} BlockingIssues={issues}; Warnings={warnings}";
    }

    private static void ValidateContext(RevokeProcessContext context, bool requireReason)
    {
        if (context.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group before loading reopen readiness.");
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
            throw new AppException("User context is required for payroll reopen authority.");
        }

        if (requireReason && string.IsNullOrWhiteSpace(context.RevokeReason))
        {
            throw new AppException("Reopen reason is required.");
        }
    }

    private static bool IsCurrentWagePeriodMatch(RevokeProcessContext context, RevokeReadinessSummary summary)
    {
        if (context.WageMonth == 0 || context.WageYear == 0 || summary.WageFromDate == DateTime.MinValue)
        {
            return true;
        }

        return summary.WageFromDate.Month == context.WageMonth && summary.WageFromDate.Year == context.WageYear;
    }

    private static RevokeProcessContextRecord Map(RevokeProcessContext context)
    {
        return new RevokeProcessContextRecord
        {
            CompanyId = context.CompanyId,
            PayGroupId = context.PayGroupId,
            WageMonth = context.WageMonth,
            WageYear = context.WageYear,
            UserName = context.UserName,
            RevokeReason = context.RevokeReason
        };
    }

    private static RevokeReadinessSummary Map(RevokeReadinessSummaryRecord record)
    {
        return new RevokeReadinessSummary
        {
            PayGroupName = record.PayGroupName,
            PayGroupShortName = record.PayGroupShortName,
            WageFromDate = record.WageFromDate,
            WageToDate = record.WageToDate,
            ReopenWageFromDate = record.ReopenWageFromDate,
            ReopenWageToDate = record.ReopenWageToDate,
            FinancialYearStartDate = record.FinancialYearStartDate,
            FinancialYearEndDate = record.FinancialYearEndDate,
            FinalPayrollRowCount = record.FinalPayrollRowCount,
            FinalTaxRowCount = record.FinalTaxRowCount,
            TemporaryPayrollRowCount = record.TemporaryPayrollRowCount,
            TemporaryTaxRowCount = record.TemporaryTaxRowCount,
            HasFinalPayroll = record.FinalPayrollRowCount > 0,
            HasFinalTax = record.FinalTaxRowCount > 0
        };
    }

    private static RevokeReadinessSummaryRecord Map(RevokeReadinessSummary summary)
    {
        return new RevokeReadinessSummaryRecord
        {
            PayGroupExists = true,
            PayGroupName = summary.PayGroupName,
            PayGroupShortName = summary.PayGroupShortName,
            WageFromDate = summary.WageFromDate,
            WageToDate = summary.WageToDate,
            ReopenWageFromDate = summary.ReopenWageFromDate,
            ReopenWageToDate = summary.ReopenWageToDate,
            FinancialYearStartDate = summary.FinancialYearStartDate,
            FinancialYearEndDate = summary.FinancialYearEndDate,
            FinalPayrollRowCount = summary.FinalPayrollRowCount,
            FinalTaxRowCount = summary.FinalTaxRowCount,
            TemporaryPayrollRowCount = summary.TemporaryPayrollRowCount,
            TemporaryTaxRowCount = summary.TemporaryTaxRowCount
        };
    }
}
