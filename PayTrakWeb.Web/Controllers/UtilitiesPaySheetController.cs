using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Common;
using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Abstractions.Utilities;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Common.EmployeeSearch;
using PayTrakWeb.Web.ViewModels.Transactions;
using PayTrakWeb.Web.ViewModels.Utilities;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities/PaySheet")]
public sealed class UtilitiesPaySheetController : Controller
{
    private readonly IPayGroupService _payGroupService;
    private readonly IPaySheetReportWorkspaceService _workspaceService;
    private readonly IEmployeeSelectionParser _selectionParser;
    private readonly IGeneratedArtifactService _artifactService;
    private readonly ILogger<UtilitiesPaySheetController> _logger;

    public UtilitiesPaySheetController(
        IPayGroupService payGroupService,
        IPaySheetReportWorkspaceService workspaceService,
        IEmployeeSelectionParser selectionParser,
        IGeneratedArtifactService artifactService,
        ILogger<UtilitiesPaySheetController> logger)
    {
        _payGroupService = payGroupService;
        _workspaceService = workspaceService;
        _selectionParser = selectionParser;
        _artifactService = artifactService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        string? reportKey = null,
        string? selectionMode = null,
        string? selectedEmployeeCodes = null,
        string? filterKey = null,
        string? filterValue = null,
        string? ptLocation = null,
        string? command = null,
        string? excelPath = null,
        string? exportFileToken = null,
        CancellationToken cancellationToken = default)
    {
        return await RenderAsync(
            payGroupId,
            wageMonth,
            wageYear,
            reportKey,
            selectionMode,
            selectedEmployeeCodes,
            filterKey,
            filterValue,
            ptLocation,
            command,
            excelPath,
            exportFileToken,
            cancellationToken).ConfigureAwait(false);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IndexPost(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        string? reportKey = null,
        string? selectionMode = null,
        string? selectedEmployeeCodes = null,
        string? filterKey = null,
        string? filterValue = null,
        string? ptLocation = null,
        string? command = null,
        string? excelPath = null,
        string? exportFileToken = null,
        CancellationToken cancellationToken = default)
    {
        return await RenderAsync(
            payGroupId,
            wageMonth,
            wageYear,
            reportKey,
            selectionMode,
            selectedEmployeeCodes,
            filterKey,
            filterValue,
            ptLocation,
            command,
            excelPath,
            exportFileToken,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> RenderAsync(
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? reportKey,
        string? selectionMode,
        string? selectedEmployeeCodes,
        string? filterKey,
        string? filterValue,
        string? ptLocation,
        string? command,
        string? excelPath,
        string? exportFileToken,
        CancellationToken cancellationToken)
    {
        var resolvedMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var resolvedYear = wageYear == 0 ? DateTime.Today.Year : wageYear;
        var normalizedScopeMode = _selectionParser.NormalizeScopeMode(selectionMode);
        var normalizedCommand = (command ?? string.Empty).Trim().ToLowerInvariant();
        var normalizedEmployeeCodes = normalizedScopeMode == EmployeeScopeMode.SelectedEmployees
            ? selectedEmployeeCodes?.Trim() ?? string.Empty
            : string.Empty;

        var model = new PaySheetViewModel
        {
            PayGroupId = payGroupId,
            WageMonth = resolvedMonth,
            WageYear = resolvedYear,
            ReportKey = reportKey?.Trim() ?? string.Empty,
            SelectionMode = ToViewSelectionMode(normalizedScopeMode),
            SelectedEmployeeCodesRaw = normalizedEmployeeCodes,
            FilterKey = filterKey?.Trim() ?? string.Empty,
            FilterValue = filterValue?.Trim() ?? string.Empty,
            PtLocation = ptLocation?.Trim() ?? string.Empty,
            LastCommand = normalizedCommand,
            ExcelPath = excelPath ?? string.Empty,
            ExportFileToken = (exportFileToken ?? string.Empty).Replace('\\', '/'),
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            ReportTypes = _workspaceService.GetReportDefinitions().Select(MapReportOption).ToList(),
            FilterOptions = _workspaceService.GetFilterOptions().Select(item => new PaySheetFilterOptionViewModel { Key = item.Key, Label = item.Label }).ToList(),
            PtLocations = (await _workspaceService.GetPtLocationsAsync(cancellationToken).ConfigureAwait(false))
                .Select(item => new PaySheetLocationOptionViewModel { Value = item.Value, Label = item.Label })
                .ToList()
        };

        if (payGroupId > 0)
        {
            await LoadPayGroupDescriptionAsync(model).ConfigureAwait(false);
        }

        model.FilterValues = (await _workspaceService.GetFilterValuesAsync(model.FilterKey, cancellationToken).ConfigureAwait(false))
            .Select(item => new PaySheetFilterValueViewModel { Value = item.Value, Label = item.Label })
            .ToList();

        var context = BuildContext(model);

        if (normalizedCommand is "refresh" or "employee-list")
        {
            await LoadEmployeesAsync(model, context, normalizedCommand, cancellationToken).ConfigureAwait(false);
        }

        if (normalizedCommand == "prepare" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                if (IsExportOnlyReport(model.ReportKey))
                {
                    return await ExportFileAsync(context, cancellationToken).ConfigureAwait(false);
                }

                var result = await _workspaceService.PrepareAsync(context, cancellationToken).ConfigureAwait(false);
                model.GridResult = result.Grid is null
                    ? null
                    : new PaySheetGridResultViewModel { Columns = result.Grid.Columns, Rows = result.Grid.Rows };
                model.StatusMessage = result.StatusMessage;
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to prepare Pay Sheet report.");
                model.ErrorMessage = "Unable to prepare Pay Sheet report.";
            }
        }
        else if (normalizedCommand == "export" && string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            try
            {
                return await ExportFileAsync(context, cancellationToken).ConfigureAwait(false);
            }
            catch (AppException ex)
            {
                model.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to export Pay Sheet report.");
                model.ErrorMessage = "Unable to export Pay Sheet report.";
            }
        }

        ViewData["NavigationSection"] = "Utilities";
        ViewData["Title"] = model.Title;
        model.EmployeeDrawer = BuildEmployeeDrawer(model);
        return View("~/Views/Utilities/PaySheet.cshtml", model);
    }

    private async Task<IActionResult> ExportFileAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken)
    {
        var result = await _workspaceService.ExportAsync(context, cancellationToken).ConfigureAwait(false);
        if (result.GeneratedFile is null)
        {
            throw new AppException(result.StatusMessage);
        }

        return File(
            result.GeneratedFile.Content,
            result.GeneratedFile.ContentType,
            result.GeneratedFile.FileName);
    }

    [HttpGet("Open")]
    public async Task<IActionResult> Open(string? fileToken, CancellationToken cancellationToken = default)
    {
        var token = (fileToken ?? string.Empty).Replace('\\', '/');
        if (string.IsNullOrWhiteSpace(token))
        {
            return NotFound();
        }

        var artifact = await _artifactService.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        if (artifact is null)
        {
            return NotFound();
        }

        var stream = await _artifactService.OpenAsync(token, cancellationToken).ConfigureAwait(false);
        return File(stream, artifact.ContentType, artifact.FileName);
    }

    [HttpGet("FilterValues")]
    public async Task<IActionResult> FilterValues(string? filterKey, CancellationToken cancellationToken = default)
    {
        try
        {
            var values = await _workspaceService.GetFilterValuesAsync(filterKey?.Trim(), cancellationToken).ConfigureAwait(false);
            return Json(new
            {
                success = true,
                values = values.Select(item => new
                {
                    value = item.Value,
                    label = item.Label
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Pay Sheet filter values for {FilterKey}", filterKey);
            return Json(new
            {
                success = false,
                message = "Unable to load filter values."
            });
        }
    }

    [HttpPost("Employees")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Employees(
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        string? reportKey = null,
        string? selectionMode = null,
        string? selectedEmployeeCodes = null,
        string? filterKey = null,
        string? filterValue = null,
        string? ptLocation = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var payGroups = await LoadPayGroupsAsync().ConfigureAwait(false);
            var normalizedScopeMode = _selectionParser.NormalizeScopeMode(selectionMode);
            var normalizedEmployeeCodes = normalizedScopeMode == EmployeeScopeMode.SelectedEmployees
                ? selectedEmployeeCodes?.Trim() ?? string.Empty
                : string.Empty;

            var model = new PaySheetViewModel
            {
                PayGroupId = payGroupId,
                WageMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth,
                WageYear = wageYear == 0 ? DateTime.Today.Year : wageYear,
                ReportKey = reportKey?.Trim() ?? string.Empty,
                SelectionMode = ToViewSelectionMode(normalizedScopeMode),
                SelectedEmployeeCodesRaw = normalizedEmployeeCodes,
                FilterKey = filterKey?.Trim() ?? string.Empty,
                FilterValue = filterValue?.Trim() ?? string.Empty,
                PtLocation = ptLocation?.Trim() ?? string.Empty,
                PayGroups = payGroups
            };

            if (payGroupId > 0)
            {
                await LoadPayGroupDescriptionAsync(model).ConfigureAwait(false);
            }

            var context = BuildContext(model);
            var result = await _workspaceService.LoadEmployeesAsync(context, cancellationToken).ConfigureAwait(false);

            return Json(new
            {
                success = true,
                employees = result.Employees.Select(item => new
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
            _logger.LogError(ex, "Unable to load Pay Sheet employees through AJAX.");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load Pay Sheet employees."
            });
        }
    }

    private async Task LoadPayGroupDescriptionAsync(PaySheetViewModel model)
    {
        try
        {
            var payGroup = await _payGroupService.GetByIdAsync(model.PayGroupId).ConfigureAwait(false);
            model.PayGroupDescription = payGroup?.Name ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Pay Sheet pay group description.");
            model.ErrorMessage = "Unable to load pay group.";
        }
    }

    private async Task LoadEmployeesAsync(
        PaySheetViewModel model,
        PaySheetExecutionContext context,
        string command,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(model.ErrorMessage))
        {
            return;
        }

        try
        {
            var result = await _workspaceService.LoadEmployeesAsync(context, cancellationToken).ConfigureAwait(false);
            model.Employees = result.Employees.Select(item => new PaySheetEmployeeViewModel
            {
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName
            }).ToList();

            if (command is "refresh" or "employee-list")
            {
                model.StatusMessage = $"Loaded {model.Employees.Count} employee(s) for Pay Sheet.";
            }
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Pay Sheet employees.");
            model.ErrorMessage = "Unable to load Pay Sheet employees.";
        }
    }

    private PaySheetExecutionContext BuildContext(PaySheetViewModel model)
    {
        var payGroup = model.PayGroups.FirstOrDefault(item => item.Id == model.PayGroupId);
        return new PaySheetExecutionContext
        {
            PayGroupId = model.PayGroupId,
            PayGroupCode = payGroup?.ShortName ?? payGroup?.Name ?? string.Empty,
            PayGroupDescription = model.PayGroupDescription,
            WageMonth = model.WageMonth,
            WageYear = model.WageYear,
            ReportKey = model.ReportKey,
            ScopeMode = _selectionParser.NormalizeScopeMode(model.SelectionMode),
            EmployeeCodesRaw = model.SelectedEmployeeCodesRaw,
            EmployeeCodes = _selectionParser.Parse(model.SelectedEmployeeCodesRaw),
            FilterKey = model.FilterKey,
            FilterValue = model.FilterValue,
            PtLocation = model.PtLocation,
            UserId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
            SessionId = HttpContext.Session.Id
        };
    }

    private EmployeeSearchDrawerViewModel BuildEmployeeDrawer(PaySheetViewModel model)
    {
        var selectedCodes = _selectionParser
            .Parse(model.SelectedEmployeeCodesRaw)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new EmployeeSearchDrawerViewModel
        {
            DrawerId = "paySheetEmployeeDrawer",
            BackdropId = "paySheetEmployeeDrawerBackdrop",
            Title = "Employee Selection",
            ToggleButtonId = "btnToggleEmployeeDrawer",
            SearchInputId = "paySheetEmployeeSearch",
            TableBodyId = "paySheetEmployeeTableBody",
            LoadUrl = Url.Action("Employees", "UtilitiesPaySheet") ?? string.Empty,
            SelectionMode = model.SelectionMode,
            SelectedEmployeeCodesRaw = model.SelectedEmployeeCodesRaw,
            SupportsFilterMode = false,
            SupportsIncludeTerminated = false,
            SupportsPersistedSelection = false,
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

    private static PaySheetReportOptionViewModel MapReportOption(PaySheetReportDefinition definition)
    {
        return new PaySheetReportOptionViewModel
        {
            Key = definition.Key,
            Label = definition.LegacyLabel,
            SupportsPreview = definition.SupportsPreview,
            SupportsExport = definition.SupportsExport,
            RequiresPtLocation = definition.RequiresPtLocation,
            AvailabilityStatus = definition.AvailabilityStatus
        };
    }

    private static string ToViewSelectionMode(EmployeeScopeMode mode)
    {
        return mode switch
        {
            EmployeeScopeMode.SelectedEmployees => "selection",
            EmployeeScopeMode.FilterWith => "filter",
            _ => "all"
        };
    }

    private bool IsExportOnlyReport(string? reportKey)
    {
        var definition = _workspaceService.GetReportDefinitions().FirstOrDefault(item =>
            string.Equals(item.Key, reportKey?.Trim(), StringComparison.OrdinalIgnoreCase));

        return definition is { SupportsPreview: false, SupportsExport: true };
    }
}
