using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;
using PayTrakWeb.Business.Transactions.LeaveEntry.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.LossOfPayLifecycle;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("LossOfPayLifecycle")]
public sealed class LossOfPayLifecycleController : Controller
{
    private readonly ILeaveEntryWorkspaceService _leaveEntryWorkspaceService;
    private readonly IOperationalContextService _operationalContextService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<LossOfPayLifecycleController> _logger;

    public LossOfPayLifecycleController(
        ILeaveEntryWorkspaceService leaveEntryWorkspaceService,
        IOperationalContextService operationalContextService,
        IPayGroupService payGroupService,
        ILogger<LossOfPayLifecycleController> logger)
    {
        _leaveEntryWorkspaceService = leaveEntryWorkspaceService;
        _operationalContextService = operationalContextService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("Delete")]
    public Task<IActionResult> Delete(int payGroupId, string? employeeCode, CancellationToken cancellationToken = default)
        => RenderAsync("lop-delete", payGroupId, employeeCode, cancellationToken);

    [HttpGet("Repay")]
    public Task<IActionResult> Repay(int payGroupId, string? employeeCode, CancellationToken cancellationToken = default)
        => RenderAsync("lop-repay", payGroupId, employeeCode, cancellationToken);

    private async Task<IActionResult> RenderAsync(
        string workspaceKey,
        int payGroupId,
        string? employeeCode,
        CancellationToken cancellationToken)
    {
        var model = new LossOfPayLifecycleViewModel
        {
            WorkspaceKey = workspaceKey,
            Title = GetTitle(workspaceKey),
            Description = GetDescription(workspaceKey),
            LifecycleNotice = GetNotice(workspaceKey),
            PayGroupId = payGroupId,
            EmployeeCode = employeeCode?.Trim() ?? string.Empty,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };

        try
        {
            var resolved = await _operationalContextService.ResolveAsync(new OperationalContextRequest
            {
                WorkspaceName = workspaceKey,
                PayGroupId = payGroupId > 0 ? payGroupId : null,
                SelectionMode = string.IsNullOrWhiteSpace(employeeCode) ? "All" : "Selection",
                EmployeeCodes = string.IsNullOrWhiteSpace(employeeCode) ? [] : [employeeCode.Trim()],
                ActiveState = "Active",
                ExecutionMode = OperationalExecutionMode.View,
                OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                OwnershipKey = $"{workspaceKey}:{payGroupId}:{employeeCode}"
            }, cancellationToken).ConfigureAwait(false);

            model.Execution = new LossOfPayLifecycleExecutionViewModel
            {
                ExecutionKey = resolved.Definition.ExecutionKey,
                Renderer = resolved.Definition.Renderer,
                DistributionStrategy = resolved.Definition.DistributionStrategy,
                SessionScope = resolved.Definition.SessionScope.ToString(),
                ResolvedWageDateFrom = resolved.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? "Not resolved",
                ResolvedWageDateTo = resolved.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? "Not resolved"
            };

            if (payGroupId > 0)
            {
                var workspace = await _leaveEntryWorkspaceService.LoadAsync(new LeaveEntryWorkspaceRequest
                {
                    PayGroupId = payGroupId,
                    EmployeeCode = employeeCode?.Trim() ?? string.Empty
                }, cancellationToken).ConfigureAwait(false);

                model.Rows = workspace.Rows
                    .Where(item => item.Mode == LeaveEntryMode.LossOfPay)
                    .Select(item => new LossOfPayLifecycleRowViewModel
                    {
                        Id = item.Id,
                        EmployeeCode = item.EmployeeCode,
                        EmployeeName = item.EmployeeName,
                        LeaveTypeName = item.LeaveTypeName,
                        FromDate = item.FromDate,
                        ToDate = item.ToDate,
                        TotalDays = item.TotalDays,
                        Reason = item.Reason,
                        LifecycleStatus = workspaceKey == "lop-delete"
                            ? "Candidate for controlled delete review"
                            : "Candidate for controlled repay review",
                        WorkspaceUrl = Url.Action("Index", "LeaveEntry", new
                        {
                            payGroupId,
                            employeeCode = item.EmployeeCode
                        }) ?? string.Empty
                    })
                    .ToList();
            }
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LOP lifecycle workspace load failed for {WorkspaceKey}", workspaceKey);
            model.ErrorMessage = "Unable to load loss of pay lifecycle workspace.";
        }

        ViewData["Title"] = model.Title;
        return View("~/Views/LossOfPayLifecycle/Index.cshtml", model);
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

    private static string GetTitle(string workspaceKey)
    {
        return workspaceKey switch
        {
            "lop-repay" => "LOP Repay",
            _ => "LOP Delete"
        };
    }

    private static string GetDescription(string workspaceKey)
    {
        return workspaceKey switch
        {
            "lop-repay" => "Review existing loss-of-pay rows that may require repayment handling after downstream payroll-state validation is implemented.",
            _ => "Review existing loss-of-pay rows that may require controlled deletion after downstream payroll-state validation is implemented."
        };
    }

    private static string GetNotice(string workspaceKey)
    {
        return workspaceKey switch
        {
            "lop-repay" => "Repay behavior is not yet persisted in the web layer. This workspace is intentionally a controlled review surface so operators can inspect candidate rows without bypassing payroll lifecycle rules.",
            _ => "Delete behavior is not yet persisted in the web layer. This workspace is intentionally a controlled review surface so operators can inspect candidate rows without bypassing payroll lifecycle rules."
        };
    }
}
