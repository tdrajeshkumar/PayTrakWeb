using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Common.EmployeeSearch;
using PayTrakWeb.Web.ViewModels.Transactions;
using PayTrakWeb.Web.ViewModels.Utilities;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities/TaxSheet")]
public sealed class UtilitiesTaxSheetController : Controller
{
    private readonly IPayGroupService _payGroupService;
    private readonly IOperationalContextService _operationalContextService;
    private readonly ITaxSheetWorkspaceService _workspaceService;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<UtilitiesTaxSheetController> _logger;

    public UtilitiesTaxSheetController(
        IPayGroupService payGroupService,
        IOperationalContextService operationalContextService,
        ITaxSheetWorkspaceService workspaceService,
        IWebHostEnvironment environment,
        ILogger<UtilitiesTaxSheetController> logger)
    {
        _payGroupService = payGroupService;
        _operationalContextService = operationalContextService;
        _workspaceService = workspaceService;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        bool showInactive = false,
        string? selectionMode = null,
        string? selectedEmployeeCodes = null,
        string? filterKey = null,
        string? filterValue = null,
        string? currentEmployeeCode = null,
        string? command = null,
        string? excelPath = null,
        string? exportFileToken = null,
        int employeeSelectionTotalCount = 0,
        int employeeSelectionSelectedCount = 0,
        CancellationToken cancellationToken = default)
    {
        return await RenderAsync(
            payGroupId,
            wageMonth,
            wageYear,
            showInactive,
            selectionMode,
            selectedEmployeeCodes,
            filterKey,
            filterValue,
            currentEmployeeCode,
            command,
            excelPath,
            exportFileToken,
            employeeSelectionTotalCount,
            employeeSelectionSelectedCount,
            cancellationToken).ConfigureAwait(false);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IndexPost(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        bool showInactive = false,
        string? selectionMode = null,
        string? selectedEmployeeCodes = null,
        string? filterKey = null,
        string? filterValue = null,
        string? currentEmployeeCode = null,
        string? command = null,
        string? excelPath = null,
        string? exportFileToken = null,
        int employeeSelectionTotalCount = 0,
        int employeeSelectionSelectedCount = 0,
        CancellationToken cancellationToken = default)
    {
        return await RenderAsync(
            payGroupId,
            wageMonth,
            wageYear,
            showInactive,
            selectionMode,
            selectedEmployeeCodes,
            filterKey,
            filterValue,
            currentEmployeeCode,
            command,
            excelPath,
            exportFileToken,
            employeeSelectionTotalCount,
            employeeSelectionSelectedCount,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> RenderAsync(
        int payGroupId,
        int wageMonth,
        int wageYear,
        bool showInactive,
        string? selectionMode,
        string? selectedEmployeeCodes,
        string? filterKey,
        string? filterValue,
        string? currentEmployeeCode,
        string? command,
        string? excelPath,
        string? exportFileToken,
        int employeeSelectionTotalCount,
        int employeeSelectionSelectedCount,
        CancellationToken cancellationToken)
    {
        var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var resolvedYear = wageYear == 0 ? DateTime.Today.Year : wageYear;
        var normalizedMode = NormalizeSelectionMode(selectionMode);
        var normalizedCommand = (command ?? string.Empty).Trim().ToLowerInvariant();
        var normalizedEmployeeCodes = normalizedMode == TaxWorkspaceEmployeeSelectionMode.SelectedEmployees
            ? selectedEmployeeCodes?.Trim() ?? string.Empty
            : string.Empty;
        var request = new TaxWorkspaceRequest
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ShowInactive = showInactive,
            SelectionMode = normalizedMode,
            EmployeeCodes = ParseEmployeeCodes(normalizedEmployeeCodes),
            FilterKey = filterKey?.Trim(),
            FilterValue = filterValue?.Trim(),
            CurrentEmployeeCode = currentEmployeeCode?.Trim()
        };

        var model = new TaxSheetViewModel
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ShowInactive = showInactive,
            SelectionMode = ToViewSelectionMode(normalizedMode),
            SelectedEmployeeCodesRaw = normalizedEmployeeCodes,
            FilterKey = filterKey?.Trim() ?? string.Empty,
            FilterValue = filterValue?.Trim() ?? string.Empty,
            CurrentEmployeeCode = currentEmployeeCode?.Trim() ?? string.Empty,
            ExcelPath = excelPath ?? string.Empty,
            ExportFileToken = Path.GetFileName(exportFileToken ?? string.Empty),
            EmployeeSelectionTotalCount = Math.Max(0, employeeSelectionTotalCount),
            EmployeeSelectionSelectedCount = Math.Max(0, employeeSelectionSelectedCount),
            LastCommand = normalizedCommand,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            FilterOptions = (await _workspaceService.GetFilterOptionsAsync(cancellationToken).ConfigureAwait(false))
                .Select(item => new TaxSheetFilterOptionViewModel { Key = item.Key, Label = item.Label })
                .ToList()
        };

        if (payGroupId > 0)
        {
            await LoadContextAsync(model, payGroupId, resolvedMonth, resolvedYear, showInactive, cancellationToken).ConfigureAwait(false);
        }

        model.FilterValues = (await _workspaceService.GetFilterValuesAsync(model.FilterKey, cancellationToken).ConfigureAwait(false))
            .Select(item => new TaxSheetFilterValueViewModel
            {
                Value = item.Value,
                Label = item.Label
            }).ToList();

        var shouldLoadEmployees = normalizedCommand is "refresh" or "load-employees"
                                  || !string.IsNullOrWhiteSpace(model.CurrentEmployeeCode);

        if (shouldLoadEmployees && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                await WriteEmployeeLoadTraceAsync(
                    "LoadEmployees:Start",
                    request,
                    normalizedCommand,
                    cancellationToken).ConfigureAwait(false);

                var employees = await _workspaceService.LoadEmployeesAsync(request, cancellationToken).ConfigureAwait(false);
                model.Employees = employees.Select(item => new TaxSheetEmployeeViewModel
                {
                    EmployeeCode = item.EmployeeCode,
                    EmployeeName = item.EmployeeName,
                    Selected = string.Equals(item.EmployeeCode, model.CurrentEmployeeCode, StringComparison.OrdinalIgnoreCase)
                }).ToList();
                model.EmployeeSelectionTotalCount = model.Employees.Count;
                model.EmployeeSelectionSelectedCount = normalizedMode == TaxWorkspaceEmployeeSelectionMode.SelectedEmployees
                    ? request.EmployeeCodes.Count
                    : model.Employees.Count;

                await WriteEmployeeLoadTraceAsync(
                    $"LoadEmployees:Success Count={model.Employees.Count}",
                    request,
                    normalizedCommand,
                    cancellationToken).ConfigureAwait(false);

                if (normalizedCommand is "refresh" or "load-employees")
                {
                    model.StatusMessage = $"Loaded {model.Employees.Count} employee(s) for Tax Sheet.";
                }
            }
            catch (AppException ex)
            {
                await WriteEmployeeLoadTraceAsync(
                    $"LoadEmployees:AppException {FlattenExceptionMessage(ex)}",
                    request,
                    normalizedCommand,
                    cancellationToken).ConfigureAwait(false);
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to load Tax Sheet employees.");
                await WriteEmployeeLoadTraceAsync(
                    $"LoadEmployees:Exception {FlattenExceptionMessage(ex)}",
                    request,
                    normalizedCommand,
                    cancellationToken).ConfigureAwait(false);
                model.ErrorMessage = "Unable to load Tax Sheet employees.";
            }
        }

        if (normalizedCommand == "tax-register" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                var result = await _workspaceService.LoadTaxRegisterAsync(request, cancellationToken).ConfigureAwait(false);
                model.RegisterResult = new TaxSheetRegisterViewModel
                {
                    Columns = result.Columns,
                    Rows = result.Rows
                };
                model.StatusMessage = result.Rows.Count == 0
                    ? "No Tax Register rows were returned for the selected criteria."
                    : $"Loaded {result.Rows.Count} Tax Register row(s).";
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to prepare Tax Register.");
                model.ErrorMessage = "Unable to prepare Tax Register.";
            }
        }

        var shouldLoadPreview = normalizedCommand == "export-tax-sheet" || (!string.IsNullOrWhiteSpace(model.CurrentEmployeeCode) && normalizedCommand == "tax-register");
        if (shouldLoadPreview && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                var preview = await _workspaceService.LoadTaxSheetPreviewAsync(request, cancellationToken).ConfigureAwait(false);
                model.Preview = MapPreview(preview);
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to load Tax Sheet preview.");
                model.ErrorMessage = "Unable to load Tax Sheet preview.";
            }
        }

        if (normalizedCommand == "export-tax-register" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                var generated = await _workspaceService.ExportTaxRegisterAsync(request, model.PayGroupDescription, cancellationToken).ConfigureAwait(false);
                var exportPath = await SaveExportAsync(generated, cancellationToken).ConfigureAwait(false);
                model.ExcelPath = exportPath;
                model.ExportFileToken = generated.FileName;
                model.StatusMessage = "Tax Register export created successfully.";
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to export Tax Register.");
                model.ErrorMessage = "Unable to export Tax Register.";
            }
        }
        else if (normalizedCommand == "export-tax-sheet" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                var generated = await _workspaceService.ExportTaxSheetAsync(request, cancellationToken).ConfigureAwait(false);
                var exportPath = await SaveExportAsync(generated, cancellationToken).ConfigureAwait(false);
                model.ExcelPath = exportPath;
                model.ExportFileToken = generated.FileName;
                model.StatusMessage = "Tax Sheet export created successfully.";
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to export Tax Sheet.");
                model.ErrorMessage = "Unable to export Tax Sheet.";
            }
        }

        model.EmployeeDrawer = BuildEmployeeDrawer(model);
        ViewData["NavigationSection"] = "Utilities";
        ViewData["Title"] = model.Title;
        return View("~/Views/Utilities/TaxSheet.cshtml", model);
    }

    [HttpGet("Preview")]
    public async Task<IActionResult> Preview(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        string? currentEmployeeCode = null,
        CancellationToken cancellationToken = default)
    {
        if (payGroupId <= 0 || string.IsNullOrWhiteSpace(currentEmployeeCode))
        {
            return Content(string.Empty, "text/html");
        }

        var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var resolvedYear = wageYear == 0 ? DateTime.Today.Year : wageYear;

        var request = new TaxWorkspaceRequest
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ShowInactive = false,
            SelectionMode = TaxWorkspaceEmployeeSelectionMode.All,
            EmployeeCodes = Array.Empty<string>(),
            CurrentEmployeeCode = currentEmployeeCode.Trim()
        };

        TaxSheetPreviewViewModel? previewModel = null;
        string? errorMessage = null;

        try
        {
            var preview = await _workspaceService.LoadTaxSheetPreviewAsync(request, cancellationToken).ConfigureAwait(false);
            previewModel = MapPreview(preview);
        }
        catch (AppException ex)
        {
            errorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Sheet preview for employee {EmployeeCode}", currentEmployeeCode);
            errorMessage = "Unable to load Tax Sheet preview.";
        }

        return PartialView("~/Views/Utilities/_TaxSheetPreview.cshtml", (previewModel, errorMessage));
    }

    [HttpPost("Employees")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Employees(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        bool showInactive = false,
        string? selectionMode = null,
        string? selectedEmployeeCodes = null,
        string? filterKey = null,
        string? filterValue = null,
        string? currentEmployeeCode = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
            var resolvedYear = wageYear == 0 ? DateTime.Today.Year : wageYear;
            var normalizedMode = NormalizeSelectionMode(selectionMode);
            var normalizedEmployeeCodes = normalizedMode == TaxWorkspaceEmployeeSelectionMode.SelectedEmployees
                ? selectedEmployeeCodes?.Trim() ?? string.Empty
                : string.Empty;

            var request = new TaxWorkspaceRequest
            {
                PayGroupId = payGroupId,
                WageMonth = resolvedMonth,
                WageYear = resolvedYear,
                ShowInactive = showInactive,
                SelectionMode = normalizedMode,
                EmployeeCodes = ParseEmployeeCodes(normalizedEmployeeCodes),
                FilterKey = filterKey?.Trim(),
                FilterValue = filterValue?.Trim(),
                CurrentEmployeeCode = currentEmployeeCode?.Trim()
            };

            await WriteEmployeeLoadTraceAsync(
                "AjaxLoadEmployees:Start",
                request,
                "ajax-load-employees",
                cancellationToken).ConfigureAwait(false);

            var employees = await _workspaceService.LoadEmployeesAsync(request, cancellationToken).ConfigureAwait(false);

            await WriteEmployeeLoadTraceAsync(
                $"AjaxLoadEmployees:Success Count={employees.Count}",
                request,
                "ajax-load-employees",
                cancellationToken).ConfigureAwait(false);

            return Json(new
            {
                success = true,
                employees = employees.Select(item => new
                {
                    employeeCode = item.EmployeeCode,
                    employeeName = item.EmployeeName
                })
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Sheet employees through AJAX.");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load Tax Sheet employees."
            });
        }
    }

    [HttpGet("Open")]
    public IActionResult Open(string? fileToken)
    {
        var safeToken = Path.GetFileName(fileToken ?? string.Empty);
        if (string.IsNullOrWhiteSpace(safeToken))
        {
            return NotFound();
        }

        var filePath = Path.Combine(GetExportFolder(), safeToken);
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        return PhysicalFile(
            filePath,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            safeToken);
    }

    private async Task LoadContextAsync(
        TaxSheetViewModel model,
        int payGroupId,
        int month,
        int year,
        bool showInactive,
        CancellationToken cancellationToken)
    {
        try
        {
            var payGroup = await _payGroupService.GetByIdAsync(payGroupId).ConfigureAwait(false);
            var context = await _operationalContextService.ResolveAsync(new OperationalContextRequest
            {
                WorkspaceName = "tax-sheet",
                PayGroupId = payGroupId,
                MonthCode = NormalizeMonthCode(month),
                Year = year,
                ActiveState = showInactive ? "Inactive" : "Active",
                ExecutionMode = OperationalExecutionMode.View,
                OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                OwnershipKey = $"tax-sheet:{payGroupId}:{month}:{year}:{showInactive}"
            }, cancellationToken).ConfigureAwait(false);

            model.PayGroupDescription = payGroup?.Name ?? string.Empty;
            model.WageDateFrom = context.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
            model.WageDateTo = context.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? string.Empty;
            model.ContextLoaded = true;
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to resolve Tax Sheet context.");
            model.ErrorMessage = "Unable to load Tax Sheet context.";
        }
    }

    private async Task<IReadOnlyList<TransactionPayGroupOptionViewModel>> LoadPayGroupsAsync()
    {
        return (await _payGroupService.GetAllAsync().ConfigureAwait(false))
            .Select(item => new TransactionPayGroupOptionViewModel
            {
                Id = item.Id,
                Name = item.Name,
                ShortName = item.ShortName
            }).ToList();
    }

    private EmployeeSearchDrawerViewModel BuildEmployeeDrawer(TaxSheetViewModel model)
    {
        var selectedCodes = ParseEmployeeCodes(model.SelectedEmployeeCodesRaw)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new EmployeeSearchDrawerViewModel
        {
            DrawerId = "taxSheetEmployeeDrawer",
            BackdropId = "taxSheetEmployeeDrawerBackdrop",
            Title = "Select Employees",
            Subtitle = "Load employees for the selected pay-group context, then choose one or more employee codes.",
            ToggleButtonId = "btnToggleEmployeeDrawer",
            SearchInputId = "employeeSearch",
            TableBodyId = "employeeList",
            LoadUrl = Url.Action("Employees", "UtilitiesTaxSheet") ?? string.Empty,
            SelectionModeInputName = "employeeSelectionMode",
            SelectedCodesInputName = "selectedEmployeeCodes",
            SelectionMode = model.SelectionMode == "selection" ? "selection" : "all",
            SelectedEmployeeCodesRaw = model.SelectedEmployeeCodesRaw,
            SupportsFilterMode = false,
            SupportsIncludeTerminated = true,
            IncludeTerminatedInputName = "showInactive",
            IncludeTerminatedLabel = "Show Inactive",
            IncludeTerminatedEmployees = model.ShowInactive,
            SupportsPersistedSelection = false,
            CollapseFullSelectionToAllScope = true,
            EmptyMessage = "Use Load Employees to load employees for the selected criteria.",
            Employees = model.Employees
                .Select(item => new EmployeeSearchDrawerEmployeeViewModel
                {
                    EmployeeCode = item.EmployeeCode,
                    EmployeeName = item.EmployeeName,
                    IsSelected = selectedCodes.Contains(item.EmployeeCode)
                })
                .ToList()
        };
    }

    private async Task<string> SaveExportAsync(TaxSheetGeneratedFileDto generatedFile, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(GetExportFolder());
        var exportPath = Path.Combine(GetExportFolder(), generatedFile.FileName);
        await System.IO.File.WriteAllBytesAsync(exportPath, generatedFile.Content, cancellationToken).ConfigureAwait(false);
        return exportPath;
    }

    private string GetExportFolder()
    {
        return Path.Combine(_environment.ContentRootPath, "Generated", "TaxSheet");
    }

    private async Task WriteEmployeeLoadTraceAsync(
        string stage,
        TaxWorkspaceRequest request,
        string command,
        CancellationToken cancellationToken)
    {
        var logFolder = Path.Combine(_environment.ContentRootPath, "Generated", "TaxSheet");
        Directory.CreateDirectory(logFolder);
        var logPath = Path.Combine(logFolder, "employee-load-trace.log");
        var line =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {stage} | Command={command} | PayGroupId={request.PayGroupId} | WageMonth={request.WageMonth} | WageYear={request.WageYear} | ShowInactive={request.ShowInactive} | SelectionMode={request.SelectionMode} | EmployeeCodes=[{string.Join(",", request.EmployeeCodes)}] | FilterKey={request.FilterKey} | FilterValue={request.FilterValue} | CurrentEmployeeCode={request.CurrentEmployeeCode}{Environment.NewLine}";
        await System.IO.File.AppendAllTextAsync(logPath, line, cancellationToken).ConfigureAwait(false);
    }

    private static TaxWorkspaceEmployeeSelectionMode NormalizeSelectionMode(string? selectionMode)
    {
        return (selectionMode ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "selection" => TaxWorkspaceEmployeeSelectionMode.SelectedEmployees,
            "filter" => TaxWorkspaceEmployeeSelectionMode.FilterWith,
            _ => TaxWorkspaceEmployeeSelectionMode.All
        };
    }

    private static string ToViewSelectionMode(TaxWorkspaceEmployeeSelectionMode selectionMode)
    {
        return selectionMode switch
        {
            TaxWorkspaceEmployeeSelectionMode.SelectedEmployees => "selection",
            TaxWorkspaceEmployeeSelectionMode.FilterWith => "filter",
            _ => "all"
        };
    }

    private static IReadOnlyCollection<string> ParseEmployeeCodes(string? raw)
    {
        return (raw ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string NormalizeMonthCode(int wageMonth)
    {
        return new DateTime(2000, wageMonth, 1).ToString("MMM").ToUpperInvariant();
    }

    private static string FlattenExceptionMessage(Exception ex)
    {
        var parts = new List<string>();
        Exception? current = ex;
        while (current is not null)
        {
            parts.Add(current.Message);
            current = current.InnerException;
        }

        return string.Join(" --> ", parts);
    }

    private TaxSheetPreviewViewModel MapPreview(TaxSheetPreviewDto preview)
    {
        var allSections = preview.Sections.Select(section => new TaxSheetSectionViewModel
        {
            Title = section.Title,
            Fields = section.Fields.Select(field => new TaxSheetFieldViewModel
            {
                Label = field.Label,
                Amount = field.Amount,
                TextValue = field.TextValue
            }).ToList()
        }).ToList();

        // Separate computed-values from the standard sections so the view
        // can render them in logical groups rather than a flat list.
        var standardSections = allSections
            .Where(s => !string.Equals(s.Title, "Computed Values", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var computedGroups = TaxSheetPreviewMapping.BuildComputedGroups(allSections, _logger);

        return new TaxSheetPreviewViewModel
        {
            PayGroupName = preview.PayGroupName,
            CurrentYearLabel = preview.CurrentYearLabel,
            EmployeeCode = preview.EmployeeCode,
            EmployeeName = preview.EmployeeName,
            Designation = preview.Designation,
            PanNumber = preview.PanNumber,
            Gender = preview.Gender,
            DateOfJoining = preview.DateOfJoining,
            DateOfLeaving = preview.DateOfLeaving,
            GrossSalaryRows = preview.GrossSalaryRows.Select(item => new TaxSheetGrossSalaryRowViewModel
            {
                Description = item.Description,
                MonthValues = item.MonthValues.Select(value => new TaxSheetMonthValueViewModel
                {
                    Month = value.Key,
                    Value = value.Value
                }).ToList(),
                GrossSalary = item.GrossSalary
            }).ToList(),
            Sections = standardSections,
            ComputedGroups = computedGroups
        };
    }
}
