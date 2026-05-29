using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.RevokeProcess.Contracts;
using PayTrakWeb.Business.RevokeProcess.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.RevokeProcess;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("RevokeProcess")]
public sealed class RevokeProcessController : Controller
{
    private readonly IRevokeProcessWorkflowService _workflowService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<RevokeProcessController> _logger;

    public RevokeProcessController(
        IRevokeProcessWorkflowService workflowService,
        IPayGroupService payGroupService,
        ILogger<RevokeProcessController> logger)
    {
        _workflowService = workflowService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] RevokeProcessFilterViewModel filter, CancellationToken cancellationToken)
    {
        var model = await BuildWorkspaceModelAsync(filter).ConfigureAwait(false);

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
                _logger.LogError(ex, "Payroll reopen readiness failed for pay group {PayGroupId}", filter.PayGroupId);
                model.ErrorMessage = "Unable to load payroll reopen readiness.";
            }
        }

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost("Reopen")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(RevokeProcessFilterViewModel filter, CancellationToken cancellationToken)
    {
        var model = await BuildWorkspaceModelAsync(filter).ConfigureAwait(false);

        try
        {
            var result = await _workflowService.RevokeAsync(BuildContext(filter), cancellationToken).ConfigureAwait(false);
            model.Validation = Map(result.Validation);
            model.Execution = new RevokeProcessExecutionViewModel
            {
                Success = result.Success,
                Message = result.Message,
                RevokedOn = result.RevokedOn,
                RevokedBy = result.RevokedBy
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
            _logger.LogError(ex, "Payroll reopen execution failed for pay group {PayGroupId}", filter.PayGroupId);
            model.ErrorMessage = "Unable to reopen finalized payroll period.";
        }

        ViewData["Title"] = model.Title;
        return View("Index", model);
    }

    private async Task<RevokeProcessWorkspaceViewModel> BuildWorkspaceModelAsync(RevokeProcessFilterViewModel filter)
    {
        return new RevokeProcessWorkspaceViewModel
        {
            Filter = filter,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };
    }

    private RevokeProcessContext BuildContext(RevokeProcessFilterViewModel filter)
    {
        return new RevokeProcessContext
        {
            PayGroupId = filter.PayGroupId,
            WageMonth = filter.WageMonth,
            WageYear = filter.WageYear,
            RevokeReason = filter.RevokeReason,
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

    private static void FillFilterPeriodFromReadiness(RevokeProcessWorkspaceViewModel model)
    {
        var wageFromDate = model.Validation?.Summary.WageFromDate;
        if (wageFromDate.HasValue && wageFromDate.Value != DateTime.MinValue)
        {
            model.Filter.WageMonth = wageFromDate.Value.Month;
            model.Filter.WageYear = wageFromDate.Value.Year;
        }
    }

    private static RevokeProcessValidationViewModel Map(RevokeProcessValidationResult result)
    {
        return new RevokeProcessValidationViewModel
        {
            CanRevoke = result.CanRevoke,
            BlockingIssues = result.BlockingIssues,
            Warnings = result.Warnings,
            Summary = new RevokeReadinessSummaryViewModel
            {
                HasFinalPayroll = result.Summary.HasFinalPayroll,
                HasFinalTax = result.Summary.HasFinalTax,
                WagePeriodMatches = result.Summary.WagePeriodMatches,
                PeriodAlreadyReopened = result.Summary.PeriodAlreadyReopened,
                FinalPayrollRowCount = result.Summary.FinalPayrollRowCount,
                FinalTaxRowCount = result.Summary.FinalTaxRowCount,
                TemporaryPayrollRowCount = result.Summary.TemporaryPayrollRowCount,
                TemporaryTaxRowCount = result.Summary.TemporaryTaxRowCount,
                WageFromDate = result.Summary.WageFromDate,
                WageToDate = result.Summary.WageToDate,
                ReopenWageFromDate = result.Summary.ReopenWageFromDate,
                ReopenWageToDate = result.Summary.ReopenWageToDate,
                PayGroupName = result.Summary.PayGroupName,
                PayGroupShortName = result.Summary.PayGroupShortName
            }
        };
    }
}
