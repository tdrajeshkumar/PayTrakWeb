using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;
using PayTrakWeb.Business.Transactions.LeaveEntry.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.LeaveEntry;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("LeaveEntry")]
public sealed class LeaveEntryController : Controller
{
    private readonly ILeaveEntryWorkspaceService _workspaceService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<LeaveEntryController> _logger;

    public LeaveEntryController(
        ILeaveEntryWorkspaceService workspaceService,
        IPayGroupService payGroupService,
        ILogger<LeaveEntryController> logger)
    {
        _workspaceService = workspaceService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] LeaveEntryFilterViewModel filter, CancellationToken cancellationToken)
    {
        var model = await BuildModelAsync(filter, cancellationToken).ConfigureAwait(false);
        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(LeaveEntryFormViewModel form, CancellationToken cancellationToken)
    {
        var filter = new LeaveEntryFilterViewModel
        {
            PayGroupId = form.PayGroupId,
            EmployeeCode = form.EmployeeCode,
            LeaveTypeId = form.LeaveTypeId
        };

        var model = await BuildModelAsync(filter, cancellationToken).ConfigureAwait(false);
        model.Form = form;

        try
        {
            var result = await _workspaceService.SaveAsync(new LeaveEntrySaveRequest
            {
                Id = form.Id,
                PayGroupId = form.PayGroupId,
                EmployeeCode = form.EmployeeCode,
                LeaveTypeId = form.LeaveTypeId,
                FromDate = form.FromDate,
                ToDate = form.ToDate,
                TotalDays = form.TotalDays,
                Balance = form.Balance,
                CompOffDate = form.CompOffDate,
                Reason = form.Reason,
                UserName = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
            }, cancellationToken).ConfigureAwait(false);

            model.StatusMessage = result.Message;
            model.Form = BuildDefaultForm(filter);
            model = await ReloadAfterSaveAsync(model, filter, cancellationToken).ConfigureAwait(false);
            model.StatusMessage = result.Message;
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry save failed for {EmployeeCode}", form.EmployeeCode);
            model.ErrorMessage = "Unable to save leave entry.";
        }

        ViewData["Title"] = model.Title;
        return View("Index", model);
    }

    private async Task<LeaveEntryWorkspaceViewModel> ReloadAfterSaveAsync(
        LeaveEntryWorkspaceViewModel current,
        LeaveEntryFilterViewModel filter,
        CancellationToken cancellationToken)
    {
        var refreshed = await BuildModelAsync(filter, cancellationToken).ConfigureAwait(false);
        refreshed.Form = current.Form;
        refreshed.StatusMessage = current.StatusMessage;
        refreshed.ErrorMessage = current.ErrorMessage;
        return refreshed;
    }

    private async Task<LeaveEntryWorkspaceViewModel> BuildModelAsync(
        LeaveEntryFilterViewModel filter,
        CancellationToken cancellationToken)
    {
        var model = new LeaveEntryWorkspaceViewModel
        {
            Filter = filter,
            Form = BuildDefaultForm(filter),
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };

        try
        {
            var workspace = await _workspaceService.LoadAsync(new LeaveEntryWorkspaceRequest
            {
                PayGroupId = filter.PayGroupId,
                EmployeeCode = filter.EmployeeCode,
                LeaveTypeId = filter.LeaveTypeId
            }, cancellationToken).ConfigureAwait(false);

            model.LeaveTypes = workspace.Lookup.LeaveTypes.Select(item => new LeaveTypeOptionViewModel
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                IsLossOfPay = item.IsLossOfPay
            }).ToList();

            model.PayGroupPeriod = workspace.PayGroupPeriod is null
                ? null
                : new LeaveEntryPayGroupPeriodViewModel
                {
                    PayGroupName = workspace.PayGroupPeriod.PayGroupName,
                    PayGroupShortName = workspace.PayGroupPeriod.PayGroupShortName,
                    WageDateFrom = workspace.PayGroupPeriod.WageDateFrom,
                    WageDateTo = workspace.PayGroupPeriod.WageDateTo
                };

            model.Employee = workspace.Employee is null
                ? null
                : new LeaveEntryEmployeeViewModel
                {
                    EmployeeCode = workspace.Employee.EmployeeCode,
                    EmployeeName = workspace.Employee.EmployeeName
                };

            model.Rows = workspace.Rows.Select(item => new LeaveEntryRowViewModel
            {
                Id = item.Id,
                Mode = item.Mode == LeaveEntryMode.LossOfPay ? "Loss of Pay" : "Standard Leave",
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName,
                LeaveTypeCode = item.LeaveTypeCode,
                LeaveTypeName = item.LeaveTypeName,
                FromDate = item.FromDate,
                ToDate = item.ToDate,
                TotalDays = item.TotalDays,
                Reason = item.Reason,
                WageDateFrom = item.WageDateFrom,
                WageDateTo = item.WageDateTo
            }).ToList();
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry workspace load failed for pay group {PayGroupId}", filter.PayGroupId);
            model.ErrorMessage = "Unable to load leave entry workspace.";
        }

        return model;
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

    private static LeaveEntryFormViewModel BuildDefaultForm(LeaveEntryFilterViewModel filter)
    {
        return new LeaveEntryFormViewModel
        {
            PayGroupId = filter.PayGroupId,
            EmployeeCode = filter.EmployeeCode,
            LeaveTypeId = filter.LeaveTypeId ?? 0,
            FromDate = DateTime.Today,
            ToDate = DateTime.Today,
            TotalDays = 1
        };
    }
}
