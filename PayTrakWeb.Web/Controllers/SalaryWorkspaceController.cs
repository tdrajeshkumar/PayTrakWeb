using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.SalaryWorkspace;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("SalaryWorkspace")]
public sealed class SalaryWorkspaceController : Controller
{
    private readonly IPayGroupService _payGroupService;
    private readonly IOperationalContextService _operationalContextService;
    private readonly IHybridTransactionImportHost _hybridHost;
    private readonly ILogger<SalaryWorkspaceController> _logger;

    public SalaryWorkspaceController(
        IPayGroupService payGroupService,
        IOperationalContextService operationalContextService,
        IHybridTransactionImportHost hybridHost,
        ILogger<SalaryWorkspaceController> logger)
    {
        _payGroupService = payGroupService;
        _operationalContextService = operationalContextService;
        _hybridHost = hybridHost;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        string moduleKey = "fixed-salary",
        int payGroupId = 0,
        DateTime? wageDateFrom = null,
        DateTime? wageDateTo = null,
        CancellationToken cancellationToken = default)
    {
        var modules = BuildModules();
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        var selectedModule = modules.FirstOrDefault(item => string.Equals(item.Key, moduleKey, StringComparison.OrdinalIgnoreCase))
                             ?? modules.First();

        var resolvedFrom = wageDateFrom;
        var resolvedTo = wageDateTo;
        if (payGroupId > 0)
        {
            var context = await _operationalContextService.ResolveAsync(new OperationalContextRequest
            {
                WorkspaceName = "SalaryWorkspace",
                PayGroupId = payGroupId,
                WageDateFrom = wageDateFrom,
                WageDateTo = wageDateTo,
                ExecutionMode = OperationalExecutionMode.View
            }, cancellationToken).ConfigureAwait(false);

            resolvedFrom = context.Context.WagePeriod.FromDate;
            resolvedTo = context.Context.WagePeriod.ToDate;
        }

        SalaryWorkspaceHybridContextViewModel? hybridContext = null;
        if (payGroupId > 0 && !string.IsNullOrWhiteSpace(selectedModule.ImportType))
        {
            try
            {
                var result = await _hybridHost.LoadAsync(new HybridImportContextRequest
                {
                    ImportType = selectedModule.ImportType,
                    PayGroupId = payGroupId,
                    WageDateFrom = resolvedFrom,
                    WageDateTo = resolvedTo
                }, cancellationToken).ConfigureAwait(false);
                hybridContext = MapHybridContext(result);
            }
            catch (AppException ex)
            {
                _logger.LogWarning(ex, "Salary workspace hybrid context preload failed for module {ModuleKey}", selectedModule.Key);
            }
        }

        var model = new SalaryWorkspaceViewModel
        {
            SelectedModuleKey = selectedModule.Key,
            SelectedPayGroupId = payGroupId,
            WageDateFrom = resolvedFrom,
            WageDateTo = resolvedTo,
            Modules = modules,
            HybridContext = hybridContext,
            PayGroups = payGroups.Select(item => new TransactionPayGroupOptionViewModel
            {
                Id = item.Id,
                Name = item.ShortName,
                ShortName = item.ShortName
            }).ToList()
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpGet("HybridContext")]
    public async Task<IActionResult> HybridContext(
        string moduleKey,
        int payGroupId,
        DateTime? wageDateFrom,
        DateTime? wageDateTo,
        CancellationToken cancellationToken)
    {
        try
        {
            var module = BuildModules().FirstOrDefault(item => string.Equals(item.Key, moduleKey, StringComparison.OrdinalIgnoreCase));
            if (module is null || string.IsNullOrWhiteSpace(module.ImportType))
            {
                throw new AppException("This salary module does not expose hybrid import context.");
            }

            var result = await _hybridHost.LoadAsync(new HybridImportContextRequest
            {
                ImportType = module.ImportType,
                PayGroupId = payGroupId,
                WageDateFrom = wageDateFrom,
                WageDateTo = wageDateTo
            }, cancellationToken).ConfigureAwait(false);

            return Json(new
            {
                success = true,
                data = MapHybridContext(result)
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hybrid salary workspace context load failed for module {ModuleKey}", moduleKey);
            return StatusCode(500, new { success = false, message = "Unable to load salary workspace import context." });
        }
    }

    private IReadOnlyList<SalaryWorkspaceModuleViewModel> BuildModules()
    {
        return
        [
            new SalaryWorkspaceModuleViewModel
            {
                Key = "fixed-salary",
                Label = "Fixed Salary",
                Description = "Operational master maintenance for fixed earnings, deductions, and other salary components. Bulk import uses the wide employee-component workbook.",
                WorkspaceMode = "Hybrid Operational Workspace",
                ImportType = ImportTypes.FixedSalary,
                ManualEntryUrl = Url.Action("FixedEarning", "SalaryDetail"),
                BulkImportUrl = Url.Action("Index", "Import"),
                ReviewUrl = Url.Action("Index", "Import"),
                HistoryUrl = Url.Action("FixedEarning", "SalaryDetail"),
                RelatedSurfaces =
                [
                    Link("Fixed Earnings", Url.Action("FixedEarning", "SalaryDetail")),
                    Link("Fixed Deductions", Url.Action("FixedDeduction", "SalaryDetail")),
                    Link("Fixed Others", Url.Action("FixedOther", "SalaryDetail")),
                    Link("Fixed Salary Import", Url.Action("Index", "Import"))
                ]
            },
            new SalaryWorkspaceModuleViewModel
            {
                Key = "variable-earning",
                Label = "Variable Earnings",
                Description = "Transaction workspace for earnings components with employee selection, retrieval, and inline editing. Hybrid import schema is ready from the platform foundation.",
                WorkspaceMode = "Hybrid Operational Workspace",
                ImportType = ImportTypes.VariableEarning,
                ManualEntryUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 1 }),
                ReviewUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 1 }),
                HistoryUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 1 }),
                RelatedSurfaces =
                [
                    Link("Variable Earnings Workspace", Url.Action("Index", "TransactionWorkspace", new { moduleType = 1 }))
                ]
            },
            new SalaryWorkspaceModuleViewModel
            {
                Key = "variable-deduction",
                Label = "Variable Deductions",
                Description = "Transaction workspace for deduction components. The hybrid foundation resolves pay-group component metadata and import-ready headers.",
                WorkspaceMode = "Hybrid Operational Workspace",
                ImportType = ImportTypes.VariableDeduction,
                ManualEntryUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 2 }),
                ReviewUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 2 }),
                HistoryUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 2 }),
                RelatedSurfaces =
                [
                    Link("Variable Deductions Workspace", Url.Action("Index", "TransactionWorkspace", new { moduleType = 2 }))
                ]
            },
            new SalaryWorkspaceModuleViewModel
            {
                Key = "variable-others",
                Label = "Variable Others",
                Description = "Transaction workspace for other variable salary components, backed by the same selection and retrieval shell as the other variable modules.",
                WorkspaceMode = "Hybrid Operational Workspace",
                ImportType = ImportTypes.VariableOthers,
                ManualEntryUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 3 }),
                ReviewUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 3 }),
                HistoryUrl = Url.Action("Index", "TransactionWorkspace", new { moduleType = 3 }),
                RelatedSurfaces =
                [
                    Link("Variable Others Workspace", Url.Action("Index", "TransactionWorkspace", new { moduleType = 3 }))
                ]
            },
            new SalaryWorkspaceModuleViewModel
            {
                Key = "salary-adjustment",
                Label = "Salary Adjustment",
                Description = "Controlled correction workspace for earnings, deductions, and others. Manual and import workflows both route through the adjustment operating model.",
                WorkspaceMode = "Hybrid Operational Workspace",
                ImportType = ImportTypes.SalaryAdjustment,
                ManualEntryUrl = Url.Action("Index", "AdjustmentWorkspace", new { workspaceKey = "VariableEarnings" }),
                BulkImportUrl = Url.Action("Index", "AdjustmentImport", new { importType = "AdjustmentEarning" }),
                ReviewUrl = Url.Action("Index", "AdjustmentWorkspace", new { workspaceKey = "VariableEarnings" }),
                HistoryUrl = Url.Action("History", "AdjustmentWorkspace", new { workspaceKey = "VariableEarnings" }),
                RelatedSurfaces =
                [
                    Link("Adjustment Earnings Workspace", Url.Action("Index", "AdjustmentWorkspace", new { workspaceKey = "VariableEarnings" })),
                    Link("Adjustment Deductions Workspace", Url.Action("Index", "AdjustmentWorkspace", new { workspaceKey = "Deductions" })),
                    Link("Adjustment Others Workspace", Url.Action("Index", "AdjustmentWorkspace", new { workspaceKey = "Others" })),
                    Link("Adjustment Earnings Import", Url.Action("Index", "AdjustmentImport", new { importType = "AdjustmentEarning" })),
                    Link("Adjustment Deductions Import", Url.Action("Index", "AdjustmentImport", new { importType = "AdjustmentDeduction" })),
                    Link("Adjustment Others Import", Url.Action("Index", "AdjustmentImport", new { importType = "AdjustmentOthers" }))
                ]
            }
        ];
    }

    private static SalaryWorkspaceActionLinkViewModel Link(string label, string? url)
    {
        return new SalaryWorkspaceActionLinkViewModel
        {
            Label = label,
            Url = url ?? string.Empty
        };
    }

    private static SalaryWorkspaceHybridContextViewModel MapHybridContext(HybridTransactionImportHostContext result)
    {
        return new SalaryWorkspaceHybridContextViewModel
        {
            ImportType = result.Workspace.ImportType,
            DisplayName = result.Workspace.DisplayName,
            SchemaBuilder = result.Workspace.SchemaBuilder,
            ExecutionKey = result.Workspace.ExecutionKey,
            ExecutionMode = result.Workspace.ExecutionMode.ToString(),
            SessionScope = result.Workspace.SessionScope.ToString(),
            SourceShape = result.Workspace.SourceShape.ToString(),
            ChangeMode = result.Workspace.ChangeMode.ToString(),
            SupportsEditMode = result.Workspace.SupportsEditMode,
            SupportsRevisionMode = result.Workspace.SupportsRevisionMode,
            SupportsDirectPersistence = result.Workspace.SupportsDirectPersistence,
            SupportsStaging = result.Workspace.SupportsStaging,
            ResolvedWageDateFrom = result.Workspace.ResolvedWageDateFrom,
            ResolvedWageDateTo = result.Workspace.ResolvedWageDateTo,
            EmployeeCount = result.Validation.EmployeeCount,
            ComponentCount = result.Validation.ComponentCount,
            RequiredHeaders = result.Schema.RequiredHeaders.ToList(),
            Columns = result.Schema.Columns.Select(column => new SalaryWorkspaceHybridColumnViewModel
            {
                ColumnKey = column.ColumnKey,
                HeaderText = column.HeaderText,
                ComponentCode = column.ComponentCode,
                IsRequired = column.IsRequired,
                IsReviewOnly = column.IsReviewOnly,
                IsDynamicComponent = column.IsDynamicComponent,
                AllowNegative = column.AllowNegative,
                DecimalPrecision = column.DecimalPrecision
            }).ToList(),
            Components = result.Components
                .OrderBy(component => component.DisplayOrder)
                .Select(component => new SalaryWorkspaceHybridComponentViewModel
                {
                    ComponentCode = component.ComponentCode,
                    ComponentName = component.ComponentName,
                    HeaderText = component.HeaderText,
                    DisplayOrder = component.DisplayOrder,
                    AllowNegative = component.AllowNegative,
                    DecimalPrecision = component.DecimalPrecision
                })
                .ToList()
        };
    }
}
