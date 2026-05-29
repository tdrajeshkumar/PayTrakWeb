using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Output.Abstractions;
using PayTrakWeb.Business.Execution.Output.Enums;
using PayTrakWeb.Business.Execution.Output.Models;
using PayTrakWeb.Business.Reconciliation.Contracts;
using PayTrakWeb.Business.Reconciliation.Models;
using PayTrakWeb.Business.Reconciliation.Queries;
using PayTrakWeb.Business.Reconciliation.Services;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;
using PayTrakWeb.Web.ViewModels.Reconciliation;
using PayTrakWeb.Web.ViewModels.Transactions;
using PayTrakWeb.Web.ViewModels.Utilities;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities")]
public sealed class UtilitiesOperationalController : Controller
{
    private readonly IOperationalContextService _operationalContextService;
    private readonly IPayGroupService _payGroupService;
    private readonly ISalaryDetailService _salaryDetailService;
    private readonly IViewSalaryDataSurfaceResolver _viewSalaryDataSurfaceResolver;
    private readonly IViewSalaryDataWorkspaceService _viewSalaryDataWorkspaceService;
    private readonly IViewTaxDataSurfaceResolver _viewTaxDataSurfaceResolver;
    private readonly IViewTaxDataWorkspaceService _viewTaxDataWorkspaceService;
    private readonly IReconciliationQueryService _reconciliationQueryService;
    private readonly IDocumentExecutionService _documentExecutionService;
    private readonly IWebHostEnvironment _environment;

    public UtilitiesOperationalController(
        IOperationalContextService operationalContextService,
        IPayGroupService payGroupService,
        ISalaryDetailService salaryDetailService,
        IViewSalaryDataSurfaceResolver viewSalaryDataSurfaceResolver,
        IViewSalaryDataWorkspaceService viewSalaryDataWorkspaceService,
        IViewTaxDataSurfaceResolver viewTaxDataSurfaceResolver,
        IViewTaxDataWorkspaceService viewTaxDataWorkspaceService,
        IReconciliationQueryService reconciliationQueryService,
        IDocumentExecutionService documentExecutionService,
        IWebHostEnvironment environment)
    {
        _operationalContextService = operationalContextService;
        _payGroupService = payGroupService;
        _salaryDetailService = salaryDetailService;
        _viewSalaryDataSurfaceResolver = viewSalaryDataSurfaceResolver;
        _viewSalaryDataWorkspaceService = viewSalaryDataWorkspaceService;
        _viewTaxDataSurfaceResolver = viewTaxDataSurfaceResolver;
        _viewTaxDataWorkspaceService = viewTaxDataWorkspaceService;
        _reconciliationQueryService = reconciliationQueryService;
        _documentExecutionService = documentExecutionService;
        _environment = environment;
    }

    [HttpGet("")]
    public Task<IActionResult> Index(int payGroupId, int wageMonth = 0, int wageYear = 0, string? activeState = null, CancellationToken cancellationToken = default)
    {
        return RenderAsync(
            "view-salary-data",
            "View Salary Data",
            "Resolve a shared payroll context once, then move across fixed, variable, and adjustment salary viewers without changing the analyst-facing Utilities vocabulary.",
            payGroupId,
            wageMonth,
            wageYear,
            activeState,
            cancellationToken);
    }

    [HttpGet("ViewSalaryData")]
    public Task<IActionResult> ViewSalaryData(
        int payGroupId,
        int wageMonth = 0,
        int wageYear = 0,
        string? activeState = null,
        string componentType = "all",
        string calculationType = "all",
        string entryType = "all",
        string? selectedEmployeeCode = null,
        string? command = null,
        CancellationToken cancellationToken = default)
    {
        return RenderViewSalaryDataAsync(
            payGroupId,
            wageMonth,
            wageYear,
            activeState,
            componentType,
            calculationType,
            entryType,
            selectedEmployeeCode,
            command,
            cancellationToken);
    }

    [HttpGet("ViewTaxData")]
    public Task<IActionResult> ViewTaxData(
        int payGroupId,
        int wageMonth = 0,
        int wageYear = 0,
        bool showInactive = false,
        string? selectedEmployeeCode = null,
        string? command = null,
        CancellationToken cancellationToken = default)
    {
        return RenderViewTaxDataAsync(
            payGroupId,
            wageMonth,
            wageYear,
            showInactive,
            selectedEmployeeCode,
            command,
            cancellationToken);
    }

    [HttpGet("ViewLog")]
    public IActionResult ViewLog()
    {
        return RenderPlaceholder(
            "View Log",
            "The legacy Utilities -> View Log target is still unresolved in the modernization baseline and remains parked as a utility placeholder.");
    }

    [NonAction]
    public IActionResult TaxSheetHeaderSetting()
    {
        return RedirectToAction("Index", "UtilitiesTaxSheetHeader")!;
    }

    [HttpGet("PayReconciliation")]
    public Task<IActionResult> PayReconciliation(
        int payGroupId,
        int wageMonth = 0,
        int wageYear = 0,
        string? activeState = null,
        string? reportType = null,
        string? command = null,
        string? excelPath = null,
        string? exportFileToken = null,
        int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        return RenderPayReconciliationAsync(
            payGroupId,
            wageMonth,
            wageYear,
            activeState,
            reportType,
            command,
            excelPath,
            exportFileToken,
            pageNumber,
            cancellationToken);
    }

    [HttpGet("PayReconciliation/Open")]
    public IActionResult OpenPayReconciliationExport(string? fileToken)
    {
        var safeToken = Path.GetFileName(fileToken ?? string.Empty);
        if (string.IsNullOrWhiteSpace(safeToken))
        {
            return BadRequest("Export file token is required.");
        }

        var filePath = Path.Combine(GetPayReconciliationExportFolder(), safeToken);
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("The exported workbook could not be found.");
        }

        return PhysicalFile(
            filePath,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            safeToken);
    }

    [HttpGet("PaySheet")]
    public IActionResult PaySheet(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null)
    {
        return RedirectToAction("ReportBrowser", "ReportsDocument", new
        {
            payGroupId,
            wageMonth,
            wageYear,
            selectionMode,
            navigationSection = "Utilities"
        })!;
    }

    [NonAction]
    public IActionResult TaxSheet(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null)
    {
        return RedirectToAction("Index", "UtilitiesTaxSheet", new
        {
            payGroupId,
            wageMonth,
            wageYear,
            selectionMode
        })!;
    }

    [HttpGet("TaxComponentTree")]
    public IActionResult TaxComponentTree()
    {
        return RenderPlaceholder(
            "Tax Component Tree",
            "The legacy Utilities -> Tax Component Tree target is still unresolved in the modernization baseline and remains parked as a utility placeholder.");
    }

    private async Task<IActionResult> RenderAsync(
        string workspaceKey,
        string title,
        string description,
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? activeState,
        CancellationToken cancellationToken)
    {
        var result = await _operationalContextService.ResolveAsync(new OperationalContextRequest
        {
            WorkspaceName = workspaceKey,
            PayGroupId = payGroupId > 0 ? payGroupId : null,
            MonthCode = NormalizeMonthCode(wageMonth),
            Year = ResolveYear(wageYear),
            ActiveState = string.IsNullOrWhiteSpace(activeState) ? "Active" : activeState.Trim(),
            ExecutionMode = OperationalExecutionMode.View,
            OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
            OwnershipKey = $"{workspaceKey}:{payGroupId}:{wageMonth}:{wageYear}"
        }, cancellationToken).ConfigureAwait(false);

        var model = new UtilitiesOperationalViewModel
        {
            WorkspaceKey = workspaceKey,
            Title = title,
            Description = description,
            PayGroupId = payGroupId,
            WageMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth,
            WageYear = ResolveYear(wageYear),
            ActiveState = result.Context.EmployeeSelection.ActiveState,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            Context = MapContext(result),
            Links = BuildLinks(workspaceKey, payGroupId, wageMonth == 0 ? DateTime.Today.Month : wageMonth, ResolveYear(wageYear))
        };

        ViewData["Title"] = model.Title;
        ViewData["NavigationSection"] = "Utilities";
        return View("~/Views/UtilitiesOperational/Index.cshtml", model);
    }

    private async Task<IActionResult> RenderViewSalaryDataAsync(
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? activeState,
        string componentType,
        string calculationType,
        string entryType,
        string? selectedEmployeeCode,
        string? command,
        CancellationToken cancellationToken)
    {
        var normalizedComponentType = NormalizeSalaryDataFilter(componentType, "all");
        var normalizedCalculationType = NormalizeSalaryDataFilter(calculationType, "all");
        var normalizedEntryType = NormalizeSalaryDataFilter(entryType, "all");
        var normalizedCommand = NormalizeSalaryDataFilter(command, string.Empty);
        var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var resolvedYear = ResolveYear(wageYear);
        var resolvedActiveState = string.IsNullOrWhiteSpace(activeState) ? "Active" : activeState.Trim();

        var model = new ViewSalaryDataViewModel
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ComponentType = normalizedComponentType,
            CalculationType = normalizedCalculationType,
            EntryType = normalizedEntryType,
            SelectedEmployeeCode = selectedEmployeeCode?.Trim() ?? string.Empty,
            LastCommand = normalizedCommand,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            ComponentTypeOptions = BuildComponentTypeOptions(),
            CalculationTypeOptions = BuildCalculationTypeOptions()
        };

        if (payGroupId > 0)
        {
            try
            {
                var searchContext = await _salaryDetailService
                    .GetSearchContextAsync(SalaryProcessingMode.FixedEarning, payGroupId, cancellationToken)
                    .ConfigureAwait(false);
                var context = await _operationalContextService.ResolveAsync(new OperationalContextRequest
                {
                    WorkspaceName = "view-salary-data",
                    PayGroupId = payGroupId,
                    MonthCode = NormalizeMonthCode(resolvedMonth),
                    Year = resolvedYear,
                    ActiveState = resolvedActiveState,
                    ExecutionMode = OperationalExecutionMode.View,
                    OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                    OwnershipKey = $"view-salary-data:{payGroupId}:{resolvedMonth}:{resolvedYear}"
                }, cancellationToken).ConfigureAwait(false);

                model.PayGroupDescription = searchContext.PayGroupDescription;
                model.WageDateFrom = context.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
                model.WageDateTo = context.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
                model.ContextLoaded = true;
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                model.ErrorMessage = "Unable to load salary data context.";
            }
        }

        if (normalizedCommand == "load-employees" && payGroupId > 0 && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                var employeeContext = await _salaryDetailService
                    .GetSearchContextAsync(SalaryProcessingMode.FixedEarning, payGroupId, cancellationToken)
                    .ConfigureAwait(false);

                model.Employees = employeeContext.Employees
                    .Select(item => new ViewSalaryDataEmployeeViewModel
                    {
                        EmployeeCode = item.EmpCode,
                        EmployeeName = item.Name,
                        Selected = string.Equals(item.EmpCode, model.SelectedEmployeeCode, StringComparison.OrdinalIgnoreCase)
                    })
                    .OrderBy(item => item.EmployeeCode, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (model.Employees.Count == 0)
                {
                    model.WarningMessage = "No employees were found for the selected pay group.";
                }

                if (!string.IsNullOrWhiteSpace(model.SelectedEmployeeCode)
                    && model.Employees.All(item => !string.Equals(item.EmployeeCode, model.SelectedEmployeeCode, StringComparison.OrdinalIgnoreCase)))
                {
                    model.SelectedEmployeeCode = string.Empty;
                }
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                model.ErrorMessage = "Unable to load employees for the selected pay group.";
            }
        }

        model.ViewerOptions = BuildSalaryDataViewerOptions(
            payGroupId,
            resolvedMonth,
            resolvedYear,
            model.WageDateFrom,
            model.WageDateTo,
            normalizedComponentType,
            normalizedCalculationType).ToList();

        var resolutionRequest = BuildViewSalaryResolutionRequest(
            model.PayGroupId,
            model.WageDateFrom,
            model.WageDateTo,
            normalizedComponentType,
            normalizedCalculationType);
        var resolution = _viewSalaryDataSurfaceResolver.Resolve(resolutionRequest);

        if (normalizedCommand == "get-records")
        {
            if (resolution.Status == ViewSalaryResolutionStatus.FilterMode)
            {
                model.StatusMessage = resolution.ValidationMessage;
            }
            else if (resolution.Status == ViewSalaryResolutionStatus.ValidationError
                     || resolution.Status == ViewSalaryResolutionStatus.ResolutionError)
            {
                model.ErrorMessage = resolution.ValidationMessage ?? "Unable to resolve a salary data surface.";
            }
            else
            {
                var viewer = model.ViewerOptions.FirstOrDefault(item => string.Equals(item.Key, resolution.ModuleKey, StringComparison.OrdinalIgnoreCase));
                if (viewer is null)
                {
                    model.ErrorMessage = "The selected salary data surface is not available for the current context.";
                }
                else if (viewer.UsesSharedHost)
                {
                    await LoadSharedHostGridAsync(model, viewer, resolvedMonth, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    return Redirect(viewer.TargetUrl);
                }
            }
        }
        else if (normalizedCommand == "find" && model.ContextLoaded)
        {
            model.StatusMessage = $"Loaded pay-group context for the selected component and calculation filters.";
        }
        else if (normalizedCommand == "load-employees" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            model.StatusMessage = $"Loaded {model.Employees.Count} employee(s) for the selected pay group.";
        }

        ViewData["Title"] = model.Title;
        ViewData["NavigationSection"] = "Utilities";
        return View("~/Views/Utilities/ViewSalaryData.cshtml", model);
    }

    private async Task<IActionResult> RenderViewTaxDataAsync(
        int payGroupId,
        int wageMonth,
        int wageYear,
        bool showInactive,
        string? selectedEmployeeCode,
        string? command,
        CancellationToken cancellationToken)
    {
        var normalizedCommand = NormalizeSalaryDataFilter(command, string.Empty);
        var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var resolvedYear = ResolveYear(wageYear);
        var resolvedActiveState = showInactive ? "Inactive" : "Active";
        var resolvedFinancialYear = resolvedMonth >= 4 ? resolvedYear : resolvedYear - 1;

        var model = new ViewTaxDataViewModel
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            FinancialYear = resolvedFinancialYear,
            ShowInactive = showInactive,
            SelectedEmployeeCode = selectedEmployeeCode?.Trim() ?? string.Empty,
            LastCommand = normalizedCommand,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false)
        };

        if (payGroupId > 0)
        {
            try
            {
                var searchContext = await _salaryDetailService
                    .GetSearchContextAsync(SalaryProcessingMode.FixedEarning, payGroupId, cancellationToken)
                    .ConfigureAwait(false);
                var context = await _operationalContextService.ResolveAsync(new OperationalContextRequest
                {
                    WorkspaceName = "view-tax-data",
                    PayGroupId = payGroupId,
                    MonthCode = NormalizeMonthCode(resolvedMonth),
                    Year = resolvedYear,
                    ActiveState = resolvedActiveState,
                    ExecutionMode = OperationalExecutionMode.View,
                    OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                    OwnershipKey = $"view-tax-data:{payGroupId}:{resolvedMonth}:{resolvedYear}:{resolvedActiveState}"
                }, cancellationToken).ConfigureAwait(false);

                model.PayGroupDescription = searchContext.PayGroupDescription;
                model.WageDateFrom = context.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
                model.WageDateTo = context.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
                model.ContextLoaded = true;
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                model.ErrorMessage = "Unable to load tax data context.";
            }
        }

        var shouldLoadEmployees = normalizedCommand == "load-employees"
                                  || (normalizedCommand == "get-records" && payGroupId > 0)
                                  || (!string.IsNullOrWhiteSpace(model.SelectedEmployeeCode) && payGroupId > 0);

        if (shouldLoadEmployees && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                var employees = await _viewTaxDataWorkspaceService
                    .LoadEmployeesAsync(payGroupId, showInactive, cancellationToken)
                    .ConfigureAwait(false);

                model.Employees = employees
                    .Select(item => new ViewTaxDataEmployeeViewModel
                    {
                        EmployeeCode = item.EmployeeCode,
                        EmployeeName = item.EmployeeName
                    })
                    .OrderBy(item => item.EmployeeCode, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (normalizedCommand == "load-employees" && model.Employees.Count == 0)
                {
                    model.WarningMessage = showInactive
                        ? "No inactive employees were found for the selected pay group."
                        : "No active employees were found for the selected pay group.";
                }
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception)
            {
                model.ErrorMessage = "Unable to load employees for the selected pay group.";
            }
        }

        var resolution = _viewTaxDataSurfaceResolver.Resolve(new ViewTaxResolutionRequest
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ActiveState = resolvedActiveState,
            SelectedEmployeeCode = model.SelectedEmployeeCode
        });

        if (normalizedCommand == "get-records")
        {
            if (resolution.Status == ViewTaxResolutionStatus.FilterMode)
            {
                model.StatusMessage = resolution.ValidationMessage;
            }
            else if (resolution.Status == ViewTaxResolutionStatus.ValidationError
                     || resolution.Status == ViewTaxResolutionStatus.ResolutionError)
            {
                model.ErrorMessage = resolution.ValidationMessage ?? "Unable to resolve a tax data surface.";
            }
            else
            {
                try
                {
                    var grid = await _viewTaxDataWorkspaceService
                        .LoadSharedGridAsync(payGroupId, resolution.SelectedEmployeeCode ?? string.Empty, resolvedMonth, resolvedYear, cancellationToken)
                        .ConfigureAwait(false);

                    model.SharedGridLoaded = true;
                    model.SharedGrid = new ViewTaxDataSharedGridViewModel
                    {
                        EmployeeCode = grid.EmployeeCode,
                        EmployeeName = grid.EmployeeName,
                        Rows = grid.Rows.Select(row => new ViewTaxDataSharedGridRowViewModel
                        {
                            ShortName = row.ShortName,
                            Description = row.Description,
                            Amount = row.Amount
                        }).ToList()
                    };

                    if (model.SharedGrid.Rows.Count == 0)
                    {
                        model.WarningMessage = "No tax data rows were returned for the selected employee and period.";
                    }
                }
                catch (AppException ex)
                {
                    model.ErrorMessage = ex.Message;
                }
                catch (Exception)
                {
                    model.ErrorMessage = "Unable to load tax data for the selected employee.";
                }
            }
        }
        else if (normalizedCommand == "find" && model.ContextLoaded)
        {
            model.StatusMessage = "Loaded pay-group tax context for the selected month and year.";
        }
        else if (normalizedCommand == "load-employees" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            model.StatusMessage = $"Loaded {model.Employees.Count} employee(s) for the selected pay group.";
        }

        ViewData["Title"] = model.Title;
        ViewData["NavigationSection"] = "Utilities";
        return View("~/Views/Utilities/ViewTaxData.cshtml", model);
    }

    private async Task LoadSharedHostGridAsync(
        ViewSalaryDataViewModel model,
        ViewSalaryDataViewerViewModel viewer,
        int resolvedMonth,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.SelectedEmployeeCode))
        {
            model.ErrorMessage = "Select an employee before loading shared salary data.";
            return;
        }

        var employee = model.Employees.FirstOrDefault(item =>
            string.Equals(item.EmployeeCode, model.SelectedEmployeeCode, StringComparison.OrdinalIgnoreCase));

        if (employee is null)
        {
            model.ErrorMessage = "The selected employee is no longer available in the current pay-group scope.";
            return;
        }

        var calculationTypeId = ResolveSharedSalaryCalculationTypeId(viewer.Family);
        var componentTypeId = ResolveSharedSalaryComponentTypeId(viewer.ComponentType);
        var monthCode = NormalizeMonthCode(resolvedMonth);

        if (string.IsNullOrWhiteSpace(monthCode))
        {
            model.ErrorMessage = "Select a valid month before loading shared salary data.";
            return;
        }

        var grid = await _viewSalaryDataWorkspaceService.LoadSharedGridAsync(
            model.PayGroupId,
            employee.EmployeeCode,
            model.WageYear,
            monthCode,
            calculationTypeId,
            componentTypeId,
            cancellationToken).ConfigureAwait(false);

        model.SharedGrid = new ViewSalaryDataSharedGridViewModel
        {
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName,
            Rows = grid.Rows.Select(row => new ViewSalaryDataSharedGridRowViewModel
            {
                ShortName = row.ShortName,
                Actual = row.Actual,
                Earned = row.Earned,
                Lop = row.Lop,
                Arrears = row.Arrears,
                Adjustments = row.Adjustments,
                ArrAdj = row.ArrAdj
            }).ToList()
        };
        model.SharedGridLoaded = true;
        if (grid.Rows.Count == 0)
        {
            model.WarningMessage = "No shared salary data rows were found for the selected employee. Please check payroll process.";
        }
        else
        {
            model.StatusMessage = $"Loaded {grid.Rows.Count} salary data row(s) for {employee.EmployeeCode}.";
        }
    }

    private async Task<IActionResult> RenderPayReconciliationAsync(
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? activeState,
        string? reportType,
        string? command,
        string? excelPath,
        string? exportFileToken,
        int pageNumber,
        CancellationToken cancellationToken)
    {
        var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var resolvedYear = ResolveYear(wageYear);
        var normalizedCommand = (command ?? string.Empty).Trim().ToLowerInvariant();
        var normalizedReportType = NormalizeReconciliationReportType(reportType);

        var model = new PayReconciliationViewModel
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ActiveState = string.IsNullOrWhiteSpace(activeState) ? "Active" : activeState.Trim(),
            SelectedReportType = normalizedReportType,
            PageNumber = pageNumber <= 0 ? 1 : pageNumber,
            ExcelPath = excelPath ?? string.Empty,
            ExportFileToken = Path.GetFileName(exportFileToken ?? string.Empty),
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            ReportTypes = BuildReconciliationReportTypes()
        };

        PayGroupDto? payGroup = null;
        OperationalContextResolutionResult? operationalContext = null;

        if (payGroupId > 0)
        {
            payGroup = await _payGroupService.GetByIdAsync(payGroupId).ConfigureAwait(false);
            model.PayGroupDescription = payGroup?.Name ?? string.Empty;

            operationalContext = await _operationalContextService.ResolveAsync(new OperationalContextRequest
            {
                WorkspaceName = "pay-reconciliation",
                PayGroupId = payGroupId,
                MonthCode = NormalizeMonthCode(resolvedMonth),
                Year = resolvedYear,
                ActiveState = model.ActiveState,
                ExecutionMode = OperationalExecutionMode.View,
                OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                OwnershipKey = $"pay-reconciliation:{payGroupId}:{resolvedMonth}:{resolvedYear}"
            }, cancellationToken).ConfigureAwait(false);

            model.WageDateFrom = operationalContext.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
            model.WageDateTo = operationalContext.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
        }

        if (normalizedCommand == "prepare")
        {
            if (payGroupId <= 0)
            {
                model.ErrorMessage = "Select a pay group before preparing variance.";
            }
            else if (string.IsNullOrWhiteSpace(normalizedReportType))
            {
                model.ErrorMessage = "Select a report type before preparing variance.";
            }
            else
            {
                try
                {
                    var workspaceType = MapReportTypeToWorkspaceType(normalizedReportType);
                    var capabilities = ReconciliationWorkspaceCapabilityProvider.GetCapabilities(workspaceType);
                    var result = await QueryReconciliationPageAsync(
                        workspaceType,
                        payGroupId,
                        resolvedMonth,
                        resolvedYear,
                        model.PageNumber,
                        250,
                        capabilities.DefaultsToChangedOnly,
                        cancellationToken).ConfigureAwait(false);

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
                    model.StatusMessage = result.TotalRows == 0
                        ? "No variance rows were found for the selected report type."
                        : $"Loaded {result.Rows.Count} row(s) out of {result.TotalRows}.";
                    model.ShowResults = true;
                }
                catch (AppException ex)
                {
                    model.ErrorMessage = ex.Message;
                    model.ShowResults = true;
                }
                catch (NotSupportedException ex)
                {
                    model.ErrorMessage = ex.Message;
                    model.ShowResults = true;
                }
                catch (Exception)
                {
                    model.ErrorMessage = "Unable to load pay reconciliation data.";
                    model.ShowResults = true;
                }
            }
        }
        else if (normalizedCommand == "export")
        {
            if (payGroupId <= 0)
            {
                model.ErrorMessage = "Select a pay group before exporting to Excel.";
            }
            else if (string.IsNullOrWhiteSpace(normalizedReportType))
            {
                model.ErrorMessage = "Select a report type before exporting to Excel.";
            }
            else if (operationalContext is null)
            {
                model.ErrorMessage = "Unable to resolve the pay reconciliation context.";
            }
            else
            {
                try
                {
                    var workspaceType = MapReportTypeToWorkspaceType(normalizedReportType);
                    var capabilities = ReconciliationWorkspaceCapabilityProvider.GetCapabilities(workspaceType);
                    var exportRows = await QueryAllReconciliationRowsAsync(
                        workspaceType,
                        payGroupId,
                        resolvedMonth,
                        resolvedYear,
                        capabilities.DefaultsToChangedOnly,
                        cancellationToken).ConfigureAwait(false);

                    var exportResult = await _documentExecutionService.ExecuteAsync(new DocumentExecutionRequest
                    {
                        Context = operationalContext.Context,
                        Definition = operationalContext.Definition,
                        Title = BuildReconciliationExportTitle(normalizedReportType),
                        BaseFileName = BuildReconciliationExportBaseFileName(payGroup, normalizedReportType, resolvedMonth, resolvedYear),
                        DeliveryKind = DocumentDeliveryKind.Download,
                        RenderFormat = DocumentRenderFormat.Excel,
                        Columns = BuildReconciliationExportColumns(),
                        Rows = exportRows.Select(ToExportRow).ToList(),
                        Metadata = BuildReconciliationExportMetadata(payGroup, model, normalizedReportType, exportRows.Count)
                    }, cancellationToken).ConfigureAwait(false);

                    Directory.CreateDirectory(GetPayReconciliationExportFolder());
                    var exportPath = Path.Combine(GetPayReconciliationExportFolder(), exportResult.FileName);
                    await System.IO.File.WriteAllBytesAsync(exportPath, exportResult.Content, cancellationToken).ConfigureAwait(false);

                    model.Rows = exportRows.Take(250).Select(row => new ReconciliationVarianceRowViewModel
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
                    model.TotalRows = exportRows.Count;
                    model.TotalPages = exportRows.Count == 0 ? 0 : 1;
                    model.ExcelPath = exportPath;
                    model.ExportFileToken = exportResult.FileName;
                    model.ShowResults = true;
                    model.StatusMessage = $"Excel export created with {exportRows.Count} row(s).";
                }
                catch (AppException ex)
                {
                    model.ErrorMessage = ex.Message;
                    model.ShowResults = true;
                }
                catch (Exception)
                {
                    model.ErrorMessage = "Unable to export pay reconciliation to Excel.";
                    model.ShowResults = true;
                }
            }
        }

        ViewData["Title"] = "Pay Reconciliation";
        ViewData["NavigationSection"] = "Utilities";
        return View("~/Views/Utilities/PayReconciliation.cshtml", model);
    }

    private async Task<PagedResult<PayTrakWeb.Business.Reconciliation.Queries.ReconciliationVarianceRow>> QueryReconciliationPageAsync(
        ReconciliationWorkspaceType workspaceType,
        int payGroupId,
        int wageMonth,
        int wageYear,
        int pageNumber,
        int pageSize,
        bool excludeZeroVariance,
        CancellationToken cancellationToken)
    {
        return await _reconciliationQueryService.QueryAsync(new ReconciliationQuery
        {
            WorkspaceType = workspaceType,
            PayGroupId = payGroupId,
            WageMonth = wageMonth,
            WageYear = wageYear,
            ExcludeZeroVariance = excludeZeroVariance,
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<PayTrakWeb.Business.Reconciliation.Queries.ReconciliationVarianceRow>> QueryAllReconciliationRowsAsync(
        ReconciliationWorkspaceType workspaceType,
        int payGroupId,
        int wageMonth,
        int wageYear,
        bool excludeZeroVariance,
        CancellationToken cancellationToken)
    {
        const int pageSize = 1000;
        var pageNumber = 1;
        var allRows = new List<PayTrakWeb.Business.Reconciliation.Queries.ReconciliationVarianceRow>();

        while (true)
        {
            var page = await QueryReconciliationPageAsync(
                workspaceType,
                payGroupId,
                wageMonth,
                wageYear,
                pageNumber,
                pageSize,
                excludeZeroVariance,
                cancellationToken).ConfigureAwait(false);

            allRows.AddRange(page.Rows);

            if (page.TotalPages <= pageNumber || page.Rows.Count == 0)
            {
                break;
            }

            pageNumber++;
        }

        return allRows;
    }

    private IActionResult RenderPlaceholder(string pageTitle, string description)
    {
        ViewData["Title"] = pageTitle;
        ViewData["NavigationSection"] = "Utilities";
        return View("~/Views/Shared/Placeholder.cshtml", new MenuPageViewModel
        {
            Section = "Utilities",
            PageTitle = pageTitle,
            Description = description
        });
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

    private static UtilitiesOperationalContextViewModel MapContext(OperationalContextResolutionResult result)
    {
        return new UtilitiesOperationalContextViewModel
        {
            ExecutionKey = result.Definition.ExecutionKey,
            Renderer = result.Definition.Renderer,
            DistributionStrategy = result.Definition.DistributionStrategy,
            ExportStrategy = result.Definition.ExportStrategy,
            SessionScope = result.Definition.SessionScope.ToString(),
            SelectionMode = result.Context.EmployeeSelection.SelectionMode,
            SelectedEmployeeCount = result.Context.EmployeeSelection.EmployeeCodes.Count,
            ResolvedWageDateFrom = result.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? "Not resolved",
            ResolvedWageDateTo = result.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? "Not resolved"
        };
    }

    private IReadOnlyList<UtilitiesOperationalLinkViewModel> BuildLinks(string workspaceKey, int payGroupId, int wageMonth, int wageYear)
    {
        var links = workspaceKey switch
        {
            "view-tax-data" => BuildTaxLinks(payGroupId, wageYear),
            "pay-reconciliation" => BuildReconciliationLinks(payGroupId, wageMonth, wageYear),
            _ => BuildSalaryLinks(payGroupId, wageMonth, wageYear)
        };

        return
        [
            .. links,
            BuildLink("Mail Employees", "Generate employee-wise attachment packages and communication manifests without leaving the Utilities family.", Url.Action("Index", "UtilitiesMailEmployees", new { payGroupId, wageMonth, wageYear }) ?? "#", "Mail")
        ];
    }

    private IReadOnlyList<UtilitiesOperationalLinkViewModel> BuildSalaryLinks(int payGroupId, int wageMonth, int wageYear)
    {
        return
        [
            BuildLink("Fixed Earnings", "Open the fixed earnings viewer for payroll review.", Url.Action("FixedEarning", "SalaryDetail") ?? "#", "Fixed"),
            BuildLink("Fixed Deductions", "Open the fixed deductions viewer for the same operational family.", Url.Action("FixedDeduction", "SalaryDetail") ?? "#", "Fixed"),
            BuildLink("Fixed Others", "Open the fixed others viewer without leaving the Utilities vocabulary.", Url.Action("FixedOther", "SalaryDetail") ?? "#", "Fixed"),
            BuildLink("Salary Workspace", "Open the unified salary workspace with the current pay-group and wage-period context.", Url.Action("Index", "SalaryWorkspace", new { payGroupId, wageMonth, wageYear }) ?? "#", "Hybrid"),
            BuildLink("Variable Earnings", "Open the variable earnings transaction workspace for live operational review.", Url.Action("Index", "TransactionWorkspace", new { moduleType = 1, payGroupId, wageMonth, wageYear }) ?? "#", "Variable"),
            BuildLink("Variable Deductions", "Open the variable deductions transaction workspace for live operational review.", Url.Action("Index", "TransactionWorkspace", new { moduleType = 2, payGroupId, wageMonth, wageYear }) ?? "#", "Variable"),
            BuildLink("Variable Others", "Open the variable others transaction workspace for live operational review.", Url.Action("Index", "TransactionWorkspace", new { moduleType = 3, payGroupId, wageMonth, wageYear }) ?? "#", "Variable"),
            BuildLink("Salary Adjustment", "Open the hybrid salary adjustment shell with the same operational context.", Url.Action("Index", "SalaryWorkspace", new { payGroupId, wageMonth, wageYear, importType = "SalaryAdjustment" }) ?? "#", "Adjustment")
        ];
    }

    private IReadOnlyList<UtilitiesOperationalLinkViewModel> BuildTaxLinks(int payGroupId, int wageYear)
    {
        return
        [
            BuildLink("Tax Entry", "Open the tax declaration and proof workspace for employee-level review.", Url.Action("Index", "TaxEntry", new { payGroupId, financialYear = wageYear }) ?? "#", "Declaration"),
            BuildLink("Tax Adjustment", "Open tax adjustment rows through the existing transaction workspace.", Url.Action("Index", "TransactionWorkspace", new { moduleType = 8, payGroupId, wageYear }) ?? "#", "Adjustment"),
            BuildLink("Tax Import", "Open the paired tax import workflow without breaking the Utilities operational wording.", Url.Action("Index", "PairedImport", new { workflowName = "TaxDeclaration" }) ?? "#", "Import")
        ];
    }

    private IReadOnlyList<UtilitiesOperationalLinkViewModel> BuildReconciliationLinks(int payGroupId, int wageMonth, int wageYear)
    {
        return
        [
            BuildLink("Gross Variance", "Compare previous and current gross values before confirming payroll.", Url.Action("Index", "ReconciliationWorkspace", new { workspaceKey = "gross-variance", payGroupId, wageMonth, wageYear }) ?? "#", "Variance"),
            BuildLink("Component Variance", "Inspect component-level payroll drift for the selected period.", Url.Action("Index", "ReconciliationWorkspace", new { workspaceKey = "component-variance", payGroupId, wageMonth, wageYear }) ?? "#", "Variance"),
            BuildLink("Tax Variance", "Inspect TDS and tax variance using the same shared context.", Url.Action("Index", "ReconciliationWorkspace", new { workspaceKey = "tax-variance", payGroupId, wageMonth, wageYear }) ?? "#", "Variance")
        ];
    }

    private static UtilitiesOperationalLinkViewModel BuildLink(string title, string description, string href, string badge)
    {
        return new UtilitiesOperationalLinkViewModel
        {
            Title = title,
            Description = description,
            Href = href,
            Badge = badge
        };
    }

    private static int ResolveYear(int wageYear)
    {
        return wageYear == 0 ? DateTime.Today.Year : wageYear;
    }

    private static string? NormalizeMonthCode(int wageMonth)
    {
        if (wageMonth is < 1 or > 12)
        {
            return null;
        }

        return new DateTime(2000, wageMonth, 1).ToString("MMM").ToUpperInvariant();
    }

    private IReadOnlyList<ViewSalaryDataViewerViewModel> BuildSalaryDataViewerOptions(
        int payGroupId,
        int wageMonth,
        int wageYear,
        string wageDateFrom,
        string wageDateTo,
        string componentType,
        string calculationType)
    {
        var routes = new List<ViewSalaryDataViewerViewModel>
        {
            Viewer(
                "fixed-earning",
                "Fixed Earnings",
                "Fixed",
                "Earning",
                "Open the fixed earnings salary-detail grid with the selected Utilities context.",
                Url.Action("FixedEarning", "SalaryDetail", new { payGroupId, navigationSection = "Utilities", utilitiesSurface = "SalaryData" }) ?? "#"),
            Viewer(
                "fixed-deduction",
                "Fixed Deductions",
                "Fixed",
                "Deduction",
                "Open the fixed deductions salary-detail grid with the selected Utilities context.",
                Url.Action("FixedDeduction", "SalaryDetail", new { payGroupId, navigationSection = "Utilities", utilitiesSurface = "SalaryData" }) ?? "#"),
            Viewer(
                "fixed-other",
                "Fixed Others",
                "Fixed",
                "Others",
                "Open the fixed others salary-detail grid with the selected Utilities context.",
                Url.Action("FixedOther", "SalaryDetail", new { payGroupId, navigationSection = "Utilities", utilitiesSurface = "SalaryData" }) ?? "#"),
            Viewer(
                "variable-earning",
                "Variable Earnings",
                "Variable",
                "Earning",
                "Open the variable earnings transaction workspace with the current pay-group period.",
                Url.Action("Index", "TransactionWorkspace", BuildTransactionUtilitiesRouteValues(1, payGroupId, wageDateFrom, wageDateTo)) ?? "#"),
            Viewer(
                "variable-deduction",
                "Variable Deductions",
                "Variable",
                "Deduction",
                "Open the variable deductions transaction workspace with the current pay-group period.",
                Url.Action("Index", "TransactionWorkspace", BuildTransactionUtilitiesRouteValues(2, payGroupId, wageDateFrom, wageDateTo)) ?? "#"),
            Viewer(
                "variable-other",
                "Variable Others",
                "Variable",
                "Others",
                "Open the variable others transaction workspace with the current pay-group period.",
                Url.Action("Index", "TransactionWorkspace", BuildTransactionUtilitiesRouteValues(3, payGroupId, wageDateFrom, wageDateTo)) ?? "#"),
            Viewer(
                "formula-earning",
                "Formula Earnings",
                "Formula",
                "Earning",
                "Expose formula-driven earning results through the shared View Salary Data host.",
                string.Empty,
                usesSharedHost: true),
            Viewer(
                "formula-deduction",
                "Formula Deductions",
                "Formula",
                "Deduction",
                "Expose formula-driven deduction results through the shared View Salary Data host.",
                string.Empty,
                usesSharedHost: true),
            Viewer(
                "formula-other",
                "Formula Others",
                "Formula",
                "Others",
                "Expose formula-driven other-component results through the shared View Salary Data host.",
                string.Empty,
                usesSharedHost: true)
        };

        return routes
            .Where(item => MatchesSalaryDataComponent(item.ComponentType, componentType))
            .Where(item => MatchesSalaryDataCalculation(item.Family, calculationType))
            .ToList();
    }

    private static object BuildTransactionUtilitiesRouteValues(int moduleType, int payGroupId, string wageDateFrom, string wageDateTo)
    {
        DateTime? parsedFrom = TryParseDate(wageDateFrom);
        DateTime? parsedTo = TryParseDate(wageDateTo);

        return new
        {
            moduleType,
            payGroupId,
            wageFrom = parsedFrom,
            wageTo = parsedTo,
            navigationSection = "Utilities",
            utilitiesSurface = "SalaryData"
        };
    }

    private static ViewSalaryDataViewerViewModel Viewer(string key, string label, string family, string componentType, string description, string href)
    {
        return new ViewSalaryDataViewerViewModel
        {
            Key = key,
            Label = label,
            Family = family,
            ComponentType = componentType,
            Description = description,
            TargetUrl = href
        };
    }

    private static ViewSalaryDataViewerViewModel Viewer(string key, string label, string family, string componentType, string description, string href, bool usesSharedHost)
    {
        return new ViewSalaryDataViewerViewModel
        {
            Key = key,
            Label = label,
            Family = family,
            ComponentType = componentType,
            Description = description,
            TargetUrl = href,
            UsesSharedHost = usesSharedHost
        };
    }

    private static IReadOnlyList<ViewSalaryDataOptionViewModel> BuildComponentTypeOptions()
    {
        return
        [
            new ViewSalaryDataOptionViewModel { Value = "all", Label = "All" },
            new ViewSalaryDataOptionViewModel { Value = "earning", Label = "Earning" },
            new ViewSalaryDataOptionViewModel { Value = "deduction", Label = "Deduction" },
            new ViewSalaryDataOptionViewModel { Value = "others", Label = "Others" }
        ];
    }

    private static IReadOnlyList<ViewSalaryDataOptionViewModel> BuildCalculationTypeOptions()
    {
        return
        [
            new ViewSalaryDataOptionViewModel { Value = "all", Label = "All" },
            new ViewSalaryDataOptionViewModel { Value = "fixed", Label = "Fixed" },
            new ViewSalaryDataOptionViewModel { Value = "formula", Label = "Formula" },
            new ViewSalaryDataOptionViewModel { Value = "variable", Label = "Variable" }
        ];
    }

    private static bool MatchesSalaryDataComponent(string candidateComponentType, string selectedComponentType)
    {
        return string.Equals(selectedComponentType, "all", StringComparison.OrdinalIgnoreCase)
               || string.Equals(candidateComponentType, selectedComponentType, StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesSalaryDataCalculation(string candidateFamily, string selectedCalculationType)
    {
        return string.Equals(selectedCalculationType, "all", StringComparison.OrdinalIgnoreCase)
               || string.Equals(candidateFamily, selectedCalculationType, StringComparison.OrdinalIgnoreCase);
    }

    private static int ResolveSharedSalaryCalculationTypeId(string family)
    {
        return family.Trim().ToLowerInvariant() switch
        {
            "fixed" => 1,
            "formula" => 2,
            "variable" => 3,
            _ => 0
        };
    }

    private static int ResolveSharedSalaryComponentTypeId(string componentType)
    {
        return componentType.Trim().ToLowerInvariant() switch
        {
            "earning" => 2,
            "deduction" => 1,
            "others" => 3,
            _ => 0
        };
    }

    private static string NormalizeSalaryDataFilter(string? value, string fallback)
    {
        return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim().ToLowerInvariant();
    }

    private static ViewSalaryResolutionRequest BuildViewSalaryResolutionRequest(
        int payGroupId,
        string wageDateFrom,
        string wageDateTo,
        string componentType,
        string calculationType)
    {
        return new ViewSalaryResolutionRequest
        {
            PayGroupId = payGroupId,
            ComponentTypeId = ResolveComponentTypeId(componentType),
            CalculationTypeId = ResolveCalculationTypeId(calculationType),
            WagePeriodFrom = TryParseDate(wageDateFrom) ?? DateTime.MinValue,
            WagePeriodTo = TryParseDate(wageDateTo) ?? DateTime.MinValue
        };
    }

    private static int ResolveComponentTypeId(string componentType)
    {
        return componentType.Trim().ToLowerInvariant() switch
        {
            "deduction" => 1,
            "earning" => 2,
            "others" => 3,
            _ => 0
        };
    }

    private static int ResolveCalculationTypeId(string calculationType)
    {
        return calculationType.Trim().ToLowerInvariant() switch
        {
            "fixed" => 1,
            "formula" => 2,
            "variable" => 3,
            _ => 0
        };
    }

    private static DateTime? TryParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return DateTime.TryParse(value, out var parsed) ? parsed : null;
    }

    private static IReadOnlyList<PayReconciliationReportTypeOptionViewModel> BuildReconciliationReportTypes()
    {
        return
        [
            new PayReconciliationReportTypeOptionViewModel { Key = string.Empty, Label = "-- SELECT REPORT TYPE --" },
            new PayReconciliationReportTypeOptionViewModel { Key = "variance-report", Label = "VARIANCE REPORT" },
            new PayReconciliationReportTypeOptionViewModel { Key = "variance-report-employee-wise-component", Label = "VARIANCE REPORT EMPLOYEE WISE COMPONENT" },
            new PayReconciliationReportTypeOptionViewModel { Key = "variance-report-it-report", Label = "VARIANCE REPORT - IT REPORT" }
        ];
    }

    private static string NormalizeReconciliationReportType(string? reportType)
    {
        return (reportType ?? string.Empty).Trim().ToLowerInvariant();
    }

    private static ReconciliationWorkspaceType MapReportTypeToWorkspaceType(string reportType)
    {
        return reportType switch
        {
            "variance-report" => ReconciliationWorkspaceType.GrossVariance,
            "variance-report-employee-wise-component" => ReconciliationWorkspaceType.ComponentVariance,
            "variance-report-it-report" => ReconciliationWorkspaceType.TaxVariance,
            _ => throw new AppException("Unknown report type selected.")
        };
    }

    private static IReadOnlyList<DocumentExecutionColumn> BuildReconciliationExportColumns()
    {
        return
        [
            new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
            new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
            new DocumentExecutionColumn { Key = "ComponentCode", HeaderText = "Component Code", DisplayOrder = 3 },
            new DocumentExecutionColumn { Key = "ComponentName", HeaderText = "Component Name", DisplayOrder = 4 },
            new DocumentExecutionColumn { Key = "PreviousAmount", HeaderText = "Previous Amount", DisplayOrder = 5 },
            new DocumentExecutionColumn { Key = "CurrentAmount", HeaderText = "Current Amount", DisplayOrder = 6 },
            new DocumentExecutionColumn { Key = "VarianceAmount", HeaderText = "Variance Amount", DisplayOrder = 7 },
            new DocumentExecutionColumn { Key = "VariancePercent", HeaderText = "Variance Percent", DisplayOrder = 8 },
            new DocumentExecutionColumn { Key = "VarianceReason", HeaderText = "Variance Reason", DisplayOrder = 9 },
            new DocumentExecutionColumn { Key = "AdjustmentImpact", HeaderText = "Adjustment Impact", DisplayOrder = 10 }
        ];
    }

    private static IReadOnlyDictionary<string, string> ToExportRow(PayTrakWeb.Business.Reconciliation.Queries.ReconciliationVarianceRow row)
    {
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["EmployeeCode"] = row.EmployeeCode,
            ["EmployeeName"] = row.EmployeeName,
            ["ComponentCode"] = row.ComponentCode ?? string.Empty,
            ["ComponentName"] = row.ComponentName ?? string.Empty,
            ["PreviousAmount"] = row.PreviousAmount.ToString("0.00"),
            ["CurrentAmount"] = row.CurrentAmount.ToString("0.00"),
            ["VarianceAmount"] = row.VarianceAmount.ToString("0.00"),
            ["VariancePercent"] = row.VariancePercent.ToString("0.00"),
            ["VarianceReason"] = row.VarianceReason ?? string.Empty,
            ["AdjustmentImpact"] = row.HasAdjustmentImpact ? "Yes" : "No"
        };
    }

    private static IReadOnlyDictionary<string, string> BuildReconciliationExportMetadata(
        PayGroupDto? payGroup,
        PayReconciliationViewModel model,
        string reportType,
        int rowCount)
    {
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Pay Group"] = payGroup?.ShortName ?? string.Empty,
            ["Pay Group Description"] = model.PayGroupDescription,
            ["Wage Period"] = $"{model.WageDateFrom} to {model.WageDateTo}",
            ["Report Type"] = ResolveReportTypeLabel(reportType),
            ["Export Rows"] = rowCount.ToString()
        };
    }

    private static string BuildReconciliationExportTitle(string reportType)
    {
        return $"Pay Reconciliation - {ResolveReportTypeLabel(reportType)}";
    }

    private static string BuildReconciliationExportBaseFileName(PayGroupDto? payGroup, string reportType, int wageMonth, int wageYear)
    {
        var payGroupCode = string.IsNullOrWhiteSpace(payGroup?.ShortName) ? "PAYGROUP" : payGroup.ShortName.Trim().ToUpperInvariant();
        var reportKey = reportType.Replace('-', '_').ToUpperInvariant();
        return $"{payGroupCode}_{reportKey}_{wageYear}_{wageMonth:00}_{DateTime.Now:yyyyMMddHHmmss}";
    }

    private string GetPayReconciliationExportFolder()
    {
        return Path.Combine(_environment.ContentRootPath, "Generated", "PayReconciliation");
    }

    private static string ResolveReportTypeLabel(string reportType)
    {
        return reportType switch
        {
            "variance-report" => "VARIANCE REPORT",
            "variance-report-employee-wise-component" => "VARIANCE REPORT EMPLOYEE WISE COMPONENT",
            "variance-report-it-report" => "VARIANCE REPORT - IT REPORT",
            _ => reportType
        };
    }
}
