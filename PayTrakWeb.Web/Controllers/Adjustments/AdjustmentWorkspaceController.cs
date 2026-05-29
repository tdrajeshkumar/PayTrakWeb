using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Adjustments.Contracts;
using PayTrakWeb.Business.Adjustments.Models;
using PayTrakWeb.Business.Adjustments.Queries;
using PayTrakWeb.Business.Adjustments.Services;
using PayTrakWeb.Business.Adjustments.Workflow;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Adjustments.Workspace;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers.Adjustments;

[RequireLogin]
[Route("Adjustments")]
public sealed class AdjustmentWorkspaceController : Controller
{
    private readonly IAdjustmentLedgerQueryService _ledgerQueryService;
    private readonly IManualAdjustmentWorkflowService _workflowService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<AdjustmentWorkspaceController> _logger;

    public AdjustmentWorkspaceController(
        IAdjustmentLedgerQueryService ledgerQueryService,
        IManualAdjustmentWorkflowService workflowService,
        IPayGroupService payGroupService,
        ILogger<AdjustmentWorkspaceController> logger)
    {
        _ledgerQueryService = ledgerQueryService;
        _workflowService = workflowService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("{workspaceKey}")]
    public async Task<IActionResult> Index(string workspaceKey, [FromQuery] AdjustmentLedgerFilterViewModel filter, CancellationToken cancellationToken)
    {
        var workspaceType = ResolveWorkspaceType(workspaceKey);
        var payGroups = await LoadPayGroupsAsync().ConfigureAwait(false);
        filter.WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType);
        filter.WageMonth = filter.WageMonth == 0 ? DateTime.Today.Month : filter.WageMonth;
        filter.WageYear = filter.WageYear == 0 ? DateTime.Today.Year : filter.WageYear;
        filter.PageNumber = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize <= 0 ? 50 : filter.PageSize;

        var model = new AdjustmentWorkspaceViewModel
        {
            WorkspaceKey = filter.WorkspaceKey,
            ImportRouteKey = AdjustmentWorkspaceTypeMapper.ToImportType(workspaceType),
            Title = AdjustmentWorkspaceTypeMapper.ToWorkspaceTitle(workspaceType),
            Section = "Adjustments",
            Filter = filter,
            PayGroups = payGroups,
            StatusMessage = TempData["AdjustmentStatusMessage"]?.ToString(),
            ErrorMessage = TempData["AdjustmentErrorMessage"]?.ToString()
        };

        if (filter.PayGroupId > 0)
        {
            try
            {
                var ledgerQuery = new AdjustmentLedgerQuery
                {
                    WorkspaceType = workspaceType,
                    PayGroupId = filter.PayGroupId,
                    WageMonth = filter.WageMonth,
                    WageYear = filter.WageYear,
                    EmployeeCode = filter.EmployeeCode,
                    ComponentCode = filter.ComponentCode,
                    SourceType = filter.SourceType,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                };

                model.Summary = MapSummary(await _ledgerQueryService.GetSummaryAsync(
                    ledgerQuery,
                    cancellationToken).ConfigureAwait(false));

                var result = await _ledgerQueryService.QueryAsync(ledgerQuery, cancellationToken).ConfigureAwait(false);

                model.Rows = result.Rows.Select(row => new AdjustmentLedgerRowViewModel
                {
                    AdjustmentId = row.AdjustmentId,
                    EmployeeCode = row.EmployeeCode,
                    EmployeeName = row.EmployeeName,
                    ComponentCode = row.ComponentCode,
                    ComponentName = row.ComponentName,
                    Amount = row.Amount,
                    Remarks = row.Remarks,
                    SourceType = row.SourceType.ToString(),
                    CreatedBy = row.CreatedBy,
                    CreatedOn = row.CreatedOn,
                    HasConflict = row.HasConflict,
                    ConflictReason = row.ConflictReason
                }).ToList();
                model.TotalRows = result.TotalRows;
                model.TotalPages = result.TotalPages;
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Adjustment workspace query failed for {WorkspaceKey}", workspaceKey);
                model.ErrorMessage = "Unable to load the adjustment workspace.";
            }
        }

        ViewData["Title"] = model.Title;
        return View("~/Views/Adjustments/Workspace/Index.cshtml", model);
    }

    [HttpGet("{workspaceKey}/Create")]
    public async Task<IActionResult> Create(string workspaceKey, int payGroupId = 0, int wageMonth = 0, int wageYear = 0)
    {
        var workspaceType = ResolveWorkspaceType(workspaceKey);
        var model = new CreateManualAdjustmentViewModel
        {
            WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType),
            ImportRouteKey = AdjustmentWorkspaceTypeMapper.ToImportType(workspaceType),
            Title = AdjustmentWorkspaceTypeMapper.ToCreateTitle(workspaceType),
            Section = "Adjustments",
            PayGroupId = payGroupId,
            WageMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth,
            WageYear = wageYear == 0 ? DateTime.Today.Year : wageYear,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };

        ViewData["Title"] = model.Title;
        return View("~/Views/Adjustments/Workspace/Create.cshtml", model);
    }

    [HttpPost("{workspaceKey}/Review")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(string workspaceKey, CreateManualAdjustmentViewModel model, CancellationToken cancellationToken)
    {
        var workspaceType = ResolveWorkspaceType(workspaceKey);

        try
        {
            await _workflowService.CreateAsync(new CreateManualAdjustmentRequest
            {
                WorkspaceType = workspaceType,
                CompanyId = model.CompanyId,
                PayGroupId = model.PayGroupId,
                WageMonth = model.WageMonth,
                WageYear = model.WageYear,
                EmployeeCode = model.EmployeeCode,
                ComponentCode = model.ComponentCode,
                Amount = model.Amount,
                Remarks = model.Remarks,
                UserName = CurrentUser()
            }, cancellationToken).ConfigureAwait(false);

            var validation = await _workflowService.ValidateAsync(new ValidateManualAdjustmentRequest
            {
                WorkspaceType = workspaceType,
                CompanyId = model.CompanyId,
                PayGroupId = model.PayGroupId,
                WageMonth = model.WageMonth,
                WageYear = model.WageYear,
                EmployeeCode = model.EmployeeCode,
                ComponentCode = model.ComponentCode,
                Amount = model.Amount,
                Remarks = model.Remarks,
                UserName = CurrentUser()
            }, cancellationToken).ConfigureAwait(false);

            var reviewModel = new ReviewManualAdjustmentViewModel
            {
                WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType),
                ImportRouteKey = AdjustmentWorkspaceTypeMapper.ToImportType(workspaceType),
                Title = $"Review {AdjustmentWorkspaceTypeMapper.ToCreateTitle(workspaceType).Replace("Create ", string.Empty)}",
                Section = "Adjustments",
                CompanyId = model.CompanyId,
                PayGroupId = model.PayGroupId,
                WageMonth = model.WageMonth,
                WageYear = model.WageYear,
                EmployeeCode = validation.Review.EmployeeCode,
                EmployeeName = validation.Review.EmployeeName,
                ComponentCode = validation.Review.ComponentCode,
                ComponentName = validation.Review.ComponentName,
                Amount = validation.Review.Amount,
                Remarks = validation.Review.Remarks,
                IsValid = validation.IsValid,
                HasConflict = validation.Review.HasConflict,
                ConflictReason = validation.Review.ConflictReason,
                Errors = validation.Errors
            };

            ViewData["Title"] = reviewModel.Title;
            return View("~/Views/Adjustments/Workspace/Review.cshtml", reviewModel);
        }
        catch (AppException ex)
        {
            model.WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType);
            model.ImportRouteKey = AdjustmentWorkspaceTypeMapper.ToImportType(workspaceType);
            model.Title = AdjustmentWorkspaceTypeMapper.ToCreateTitle(workspaceType);
            model.Errors = [ex.Message];
            model.PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false);
            ViewData["Title"] = model.Title;
            return View("~/Views/Adjustments/Workspace/Create.cshtml", model);
        }
    }

    [HttpPost("{workspaceKey}/Commit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Commit(string workspaceKey, ReviewManualAdjustmentViewModel model, CancellationToken cancellationToken)
    {
        var workspaceType = ResolveWorkspaceType(workspaceKey);

        try
        {
            var result = await _workflowService.CommitAsync(new CommitManualAdjustmentRequest
            {
                WorkspaceType = workspaceType,
                CompanyId = model.CompanyId,
                PayGroupId = model.PayGroupId,
                WageMonth = model.WageMonth,
                WageYear = model.WageYear,
                EmployeeCode = model.EmployeeCode,
                ComponentCode = model.ComponentCode,
                Amount = model.Amount,
                Remarks = model.Remarks,
                UserName = CurrentUser()
            }, cancellationToken).ConfigureAwait(false);

            if (!result.Success)
            {
                model.WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType);
                model.ImportRouteKey = AdjustmentWorkspaceTypeMapper.ToImportType(workspaceType);
                model.IsValid = false;
                model.HasConflict = result.Review.HasConflict;
                model.ConflictReason = result.Review.ConflictReason;
                model.Errors = result.Errors;
                ViewData["Title"] = model.Title;
                return View("~/Views/Adjustments/Workspace/Review.cshtml", model);
            }

            TempData["AdjustmentStatusMessage"] = "Manual adjustment committed successfully.";
            return RedirectToAction(nameof(Index), new
            {
                workspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType),
                payGroupId = model.PayGroupId,
                wageMonth = model.WageMonth,
                wageYear = model.WageYear
            });
        }
        catch (AppException ex)
        {
            model.WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType);
            model.ImportRouteKey = AdjustmentWorkspaceTypeMapper.ToImportType(workspaceType);
            model.Errors = [ex.Message];
            ViewData["Title"] = model.Title;
            return View("~/Views/Adjustments/Workspace/Review.cshtml", model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Manual adjustment commit failed for {WorkspaceKey}", workspaceKey);
            TempData["AdjustmentErrorMessage"] = "Unable to commit the manual adjustment.";
            return RedirectToAction(nameof(Index), new
            {
                workspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType),
                payGroupId = model.PayGroupId,
                wageMonth = model.WageMonth,
                wageYear = model.WageYear
            });
        }
    }

    [HttpGet("{workspaceKey}/History")]
    public async Task<IActionResult> History(string workspaceKey, [FromQuery] AdjustmentEmployeeHistoryFilterViewModel filter, CancellationToken cancellationToken)
    {
        var workspaceType = ResolveWorkspaceType(workspaceKey);
        filter.WorkspaceKey = AdjustmentWorkspaceTypeMapper.ToRouteKey(workspaceType);
        filter.PageNumber = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize <= 0 ? 25 : filter.PageSize;

        var model = new AdjustmentEmployeeHistoryViewModel
        {
            WorkspaceKey = filter.WorkspaceKey,
            Title = $"{AdjustmentWorkspaceTypeMapper.ToWorkspaceLabel(workspaceType)} Employee Adjustment History",
            PayGroupId = filter.PayGroupId,
            EmployeeCode = filter.EmployeeCode,
            Filter = filter
        };

        if (filter.PayGroupId > 0 && !string.IsNullOrWhiteSpace(filter.EmployeeCode))
        {
            try
            {
                var result = await _ledgerQueryService.QueryEmployeeHistoryAsync(new AdjustmentEmployeeHistoryQuery
                {
                    WorkspaceType = workspaceType,
                    PayGroupId = filter.PayGroupId,
                    EmployeeCode = filter.EmployeeCode,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                }, cancellationToken).ConfigureAwait(false);

                model.Rows = result.Rows.Select(row => new AdjustmentEmployeeHistoryRowViewModel
                {
                    AdjustmentId = row.AdjustmentId,
                    WageMonth = row.WageMonth,
                    WageYear = row.WageYear,
                    ComponentCode = row.ComponentCode,
                    ComponentName = row.ComponentName,
                    Amount = row.Amount,
                    Remarks = row.Remarks,
                    SourceType = row.SourceType.ToString(),
                    CreatedBy = row.CreatedBy,
                    CreatedOn = row.CreatedOn
                }).ToList();
                model.TotalRows = result.TotalRows;
                model.TotalPages = result.TotalPages;
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Adjustment employee history query failed for {WorkspaceKey} {PayGroupId} {EmployeeCode}",
                    workspaceKey,
                    filter.PayGroupId,
                    filter.EmployeeCode);
                model.ErrorMessage = "Unable to load employee adjustment history.";
            }
        }

        ViewData["Title"] = model.Title;
        return View("~/Views/Adjustments/Workspace/History.cshtml", model);
    }

    private static AdjustmentWorkspaceType ResolveWorkspaceType(string workspaceKey)
    {
        try
        {
            return AdjustmentWorkspaceTypeMapper.FromRouteKey(workspaceKey);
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

    private string CurrentUser()
    {
        return HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown";
    }

    private static AdjustmentLedgerSummaryViewModel MapSummary(AdjustmentLedgerSummary summary)
    {
        return new AdjustmentLedgerSummaryViewModel
        {
            TotalRows = summary.TotalRows,
            ManualRows = summary.ManualRows,
            ImportRows = summary.ImportRows,
            ManualAmountTotal = summary.ManualAmountTotal,
            ImportAmountTotal = summary.ImportAmountTotal
        };
    }
}
