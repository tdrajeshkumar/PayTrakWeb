using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.ConfirmProcess.Contracts;
using PayTrakWeb.Business.ConfirmProcess.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.ConfirmProcess;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("ConfirmProcess")]
public sealed class ConfirmProcessController : Controller
{
    private readonly IConfirmProcessWorkflowService _workflowService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<ConfirmProcessController> _logger;

    public ConfirmProcessController(
        IConfirmProcessWorkflowService workflowService,
        IPayGroupService payGroupService,
        ILogger<ConfirmProcessController> logger)
    {
        _workflowService = workflowService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ConfirmProcessFilterViewModel filter, CancellationToken cancellationToken)
    {
        var model = await BuildWorkspaceModelAsync(filter, cancellationToken).ConfigureAwait(false);

        if (filter.PayGroupId > 0)
        {
            try
            {
                var validation = await _workflowService.ValidateAsync(BuildContext(filter), cancellationToken).ConfigureAwait(false);
                model.Validation = Map(validation);
                FillFilterPeriodFromReadiness(model);
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Confirm readiness failed for pay group {PayGroupId}", filter.PayGroupId);
                model.ErrorMessage = "Unable to load confirm process readiness.";
            }
        }

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost("Confirm")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(ConfirmProcessFilterViewModel filter, CancellationToken cancellationToken)
    {
        var model = await BuildWorkspaceModelAsync(filter, cancellationToken).ConfigureAwait(false);

        try
        {
            var result = await _workflowService.ConfirmAsync(BuildContext(filter), cancellationToken).ConfigureAwait(false);
            model.Validation = Map(result.Validation);
            model.Execution = new ConfirmProcessExecutionViewModel
            {
                Success = result.Success,
                Message = result.Message,
                ConfirmedOn = result.ConfirmedOn,
                ConfirmedBy = result.ConfirmedBy
            };
            model.StatusMessage = result.Success ? result.Message : null;
            model.ErrorMessage = result.Success ? null : result.Message;
            FillFilterPeriodFromReadiness(model);
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Confirm process execution failed for pay group {PayGroupId}", filter.PayGroupId);
            model.ErrorMessage = "Unable to execute confirm process.";
        }

        ViewData["Title"] = model.Title;
        return View("Index", model);
    }

    private async Task<ConfirmProcessWorkspaceViewModel> BuildWorkspaceModelAsync(
        ConfirmProcessFilterViewModel filter,
        CancellationToken cancellationToken)
    {
        return new ConfirmProcessWorkspaceViewModel
        {
            Filter = filter,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };
    }

    private ConfirmProcessContext BuildContext(ConfirmProcessFilterViewModel filter)
    {
        return new ConfirmProcessContext
        {
            PayGroupId = filter.PayGroupId,
            WageMonth = filter.WageMonth,
            WageYear = filter.WageYear,
            UserName = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
        };
    }

    private async Task<IReadOnlyList<TransactionPayGroupOptionViewModel>> LoadPayGroupsAsync()
    {
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        return payGroups.Select(item => new TransactionPayGroupOptionViewModel
        {
            Id = item.Id,
            Name = item.ShortName,
            ShortName = item.ShortName
        }).ToList();
    }

    private static void FillFilterPeriodFromReadiness(ConfirmProcessWorkspaceViewModel model)
    {
        var wageFromDate = model.Validation?.Summary.WageFromDate;
        if (wageFromDate.HasValue && wageFromDate.Value != DateTime.MinValue)
        {
            model.Filter.WageMonth = wageFromDate.Value.Month;
            model.Filter.WageYear = wageFromDate.Value.Year;
        }
    }

    private static ConfirmProcessValidationViewModel Map(ConfirmProcessValidationResult result)
    {
        return new ConfirmProcessValidationViewModel
        {
            CanConfirm = result.CanConfirm,
            BlockingIssues = result.BlockingIssues,
            Warnings = result.Warnings,
            Summary = new ConfirmReadinessSummaryViewModel
            {
                HasTemporaryPayroll = result.Summary.HasTemporaryPayroll,
                HasTemporaryTax = result.Summary.HasTemporaryTax,
                HasReconciliationData = result.Summary.HasReconciliationData,
                GrossVarianceCount = result.Summary.GrossVarianceCount,
                ComponentVarianceCount = result.Summary.ComponentVarianceCount,
                TaxVarianceCount = result.Summary.TaxVarianceCount,
                WagePeriodMatches = result.Summary.WagePeriodMatches,
                WageFromDate = result.Summary.WageFromDate,
                WageToDate = result.Summary.WageToDate,
                FinancialYearStartDate = result.Summary.FinancialYearStartDate,
                FinancialYearEndDate = result.Summary.FinancialYearEndDate,
                PayGroupName = result.Summary.PayGroupName,
                PayGroupShortName = result.Summary.PayGroupShortName,
                ActiveEmployeeCount = result.Summary.ActiveEmployeeCount,
                TemporaryPayrollRows = result.Summary.TemporaryPayrollRows,
                TemporaryTaxRows = result.Summary.TemporaryTaxRows,
                ExistingFinalPayrollRows = result.Summary.ExistingFinalPayrollRows,
                ExistingFinalTaxRows = result.Summary.ExistingFinalTaxRows,
                NotProcessedEmployeeCount = result.Summary.NotProcessedEmployeeCount
            }
        };
    }
}
