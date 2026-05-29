using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Reconciliation.Contracts;
using PayTrakWeb.Business.Reconciliation.Models;
using PayTrakWeb.Business.Reconciliation.Queries;
using PayTrakWeb.Business.Reconciliation.Services;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Reconciliation;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers.Reconciliation;

[RequireLogin]
[Route("Reconciliation")]
public sealed class ReconciliationWorkspaceController : Controller
{
    private readonly IReconciliationQueryService _queryService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<ReconciliationWorkspaceController> _logger;

    public ReconciliationWorkspaceController(
        IReconciliationQueryService queryService,
        IPayGroupService payGroupService,
        ILogger<ReconciliationWorkspaceController> logger)
    {
        _queryService = queryService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("{workspaceKey?}")]
    public async Task<IActionResult> Index(
        string? workspaceKey,
        [FromQuery] ReconciliationFilterViewModel filter,
        CancellationToken cancellationToken)
    {
        var workspaceType = ResolveWorkspaceType(workspaceKey ?? filter.WorkspaceKey);
        var capabilities = ReconciliationWorkspaceCapabilityProvider.GetCapabilities(workspaceType);
        filter.WorkspaceKey = ReconciliationWorkspaceTypeMapper.ToRouteKey(workspaceType);
        filter.WageMonth = filter.WageMonth == 0 ? DateTime.Today.Month : filter.WageMonth;
        filter.WageYear = filter.WageYear == 0 ? DateTime.Today.Year : filter.WageYear;
        filter.PageNumber = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize <= 0 ? 50 : filter.PageSize;
        filter.ExcludeZeroVariance ??= capabilities.DefaultsToChangedOnly;

        var model = new ReconciliationWorkspaceViewModel
        {
            WorkspaceKey = filter.WorkspaceKey,
            Title = ReconciliationWorkspaceTypeMapper.ToTitle(workspaceType),
            Capabilities = capabilities,
            Filter = filter,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };

        if (filter.PayGroupId > 0)
        {
            try
            {
                var result = await _queryService.QueryAsync(new ReconciliationQuery
                {
                    WorkspaceType = workspaceType,
                    PayGroupId = filter.PayGroupId,
                    WageMonth = filter.WageMonth,
                    WageYear = filter.WageYear,
                    EmployeeCode = filter.EmployeeCode,
                    ComponentCode = filter.ComponentCode,
                    VarianceThreshold = filter.VarianceThreshold,
                    ExcludeZeroVariance = filter.ExcludeZeroVariance == true,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                }, cancellationToken).ConfigureAwait(false);

                model.Rows = result.Rows.Select(row => new ReconciliationVarianceRowViewModel
                {
                    EmployeeCode = row.EmployeeCode,
                    EmployeeName = row.EmployeeName,
                    ComponentCode = row.ComponentCode,
                    ComponentName = row.ComponentName,
                    PreviousAmount = row.PreviousAmount,
                    CurrentAmount = row.CurrentAmount,
                    VarianceAmount = row.VarianceAmount,
                    VariancePercent = row.VariancePercent,
                    VarianceReason = row.VarianceReason,
                    HasAdjustmentImpact = row.HasAdjustmentImpact
                }).ToList();
                model.TotalRows = result.TotalRows;
                model.TotalPages = result.TotalPages;
                model.Diagnostics = new ReconciliationDiagnosticsViewModel
                {
                    RawRows = _queryService.LastDiagnostics.RawRows,
                    NormalizedRows = _queryService.LastDiagnostics.NormalizedRows,
                    ReturnedRows = _queryService.LastDiagnostics.ReturnedRows,
                    ExecutionMilliseconds = _queryService.LastDiagnostics.ExecutionMilliseconds
                };
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (NotSupportedException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reconciliation workspace query failed for {WorkspaceKey}", filter.WorkspaceKey);
                model.ErrorMessage = "Unable to load reconciliation workspace.";
            }
        }

        ViewData["Title"] = model.Title;
        return View("~/Views/Reconciliation/Workspace/Index.cshtml", model);
    }

    private static ReconciliationWorkspaceType ResolveWorkspaceType(string? workspaceKey)
    {
        try
        {
            return ReconciliationWorkspaceTypeMapper.FromRouteKey(workspaceKey);
        }
        catch (ArgumentException ex)
        {
            throw new AppException(ex.Message);
        }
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
}
