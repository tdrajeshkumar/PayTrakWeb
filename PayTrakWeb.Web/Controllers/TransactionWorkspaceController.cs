using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Business.Dtos.Transactions.Operations;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Transactions;
using PayTrakWeb.Web.ViewModels.Transactions.Grid;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class TransactionWorkspaceController : Controller
{
    private readonly ITransactionWorkspaceService _workspaceService;
    private readonly ITransactionEmployeeService _employeeService;
    private readonly ITransactionSelectionService _selectionService;
    private readonly ITransactionSaveService _saveService;
    private readonly ITransactionImportGridService _importGridService;
    private readonly ITaxAdjustmentImportSessionService _taxAdjustmentImportSessionService;
    private readonly IPayGroupService _payGroupService;
    private readonly IOperationalContextService _operationalContextService;
    private readonly ILogger<TransactionWorkspaceController> _logger;

    public TransactionWorkspaceController(
        ITransactionWorkspaceService workspaceService,
        ITransactionEmployeeService employeeService,
        ITransactionSelectionService selectionService,
        ITransactionSaveService saveService,
        ITransactionImportGridService importGridService,
        ITaxAdjustmentImportSessionService taxAdjustmentImportSessionService,
        IPayGroupService payGroupService,
        IOperationalContextService operationalContextService,
        ILogger<TransactionWorkspaceController> logger)
    {
        _workspaceService = workspaceService;
        _employeeService = employeeService;
        _selectionService = selectionService;
        _saveService = saveService;
        _importGridService = importGridService;
        _taxAdjustmentImportSessionService = taxAdjustmentImportSessionService;
        _payGroupService = payGroupService;
        _operationalContextService = operationalContextService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        TransactionModuleType moduleType,
        bool importMode = false,
        int payGroupId = 0,
        DateTime? wageFrom = null,
        DateTime? wageTo = null,
        string? navigationSection = null,
        CancellationToken cancellationToken = default)
    {
        var workspace = await _workspaceService.BuildWorkspaceAsync(moduleType, cancellationToken);
        var payGroups = await _payGroupService.GetAllAsync();
        var filter = MapFilter(workspace.Filter);
        if (payGroupId > 0)
        {
            filter.PayGroupId = payGroupId;
        }

        if (wageFrom.HasValue)
        {
            filter.WageFrom = wageFrom;
        }

        if (wageTo.HasValue)
        {
            filter.WageTo = wageTo;
        }

        var resolvedSection = ResolveNavigationSection(importMode, navigationSection);

        var model = new TransactionWorkspaceViewModel
        {
            Title = workspace.Configuration.Title,
            Section = resolvedSection,
            IsImportMode = importMode,
            Configuration = MapConfiguration(workspace.Configuration),
            Filter = filter,
            Employees = workspace.Employees.Select(MapEmployee).ToList(),
            TotalRecords = workspace.TotalRecords,
            SelectedRecords = workspace.SelectedRecords,
            HasDirtyRows = workspace.HasDirtyRows,
            DirtyRowCount = workspace.DirtyRowCount,
            GridStateSnapshotJson = workspace.GridStateSnapshotJson,
            WorkflowMode = workspace.WorkflowMode,
            SupportsInlineEditing = workspace.SupportsInlineEditing,
            SupportsImportWorkflow = workspace.SupportsImportWorkflow,
            SupportsDirectPersistence = workspace.SupportsDirectPersistence,
            Grid = MapGrid(workspace.Grid, workspace.SupportsInlineEditing),
            PayGroups = payGroups
                .Select(item => new TransactionPayGroupOptionViewModel
                {
                    Id = item.Id,
                    Name = item.ShortName,
                    ShortName = item.ShortName
                })
                .ToList()
        };

        ViewData["NavigationSection"] = resolvedSection;
        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpGet]
    public IActionResult Import(TransactionModuleType moduleType)
    {
        return moduleType switch
        {
            TransactionModuleType.VariableEarning => RedirectToAction(
                "Index",
                "TransactionWorkspace",
                new { moduleType = (int)moduleType, importMode = true, area = string.Empty }),
            TransactionModuleType.VariableDeduction => RedirectToAction(
                "Index",
                "TransactionWorkspace",
                new { moduleType = (int)moduleType, importMode = true, area = string.Empty }),
            TransactionModuleType.VariableOthers => RedirectToAction(
                "Index",
                "TransactionWorkspace",
                new { moduleType = (int)moduleType, importMode = true, area = string.Empty }),
            TransactionModuleType.TaxAdjustmentEntry => RedirectToAction(
                "Index",
                "TransactionWorkspace",
                new { moduleType = (int)moduleType, importMode = true, area = string.Empty }),
            TransactionModuleType.AdjustmentEarning => RedirectToAction(
                "Index",
                "AdjustmentImport",
                new { importType = "AdjustmentEarning", area = string.Empty }),
            TransactionModuleType.AdjustmentDeduction => RedirectToAction(
                "Index",
                "AdjustmentImport",
                new { importType = "AdjustmentDeduction", area = string.Empty }),
            TransactionModuleType.AdjustmentOthers => RedirectToAction(
                "Index",
                "AdjustmentImport",
                new { importType = "AdjustmentOthers", area = string.Empty }),
            _ => StatusCode(StatusCodes.Status501NotImplemented, new OperationResultDto
            {
                Success = false,
                Message = "Import workflow is not implemented yet for this module."
            })
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportWorkbook(
        TransactionModuleType moduleType,
        int payGroupId,
        DateTime wageFrom,
        DateTime wageTo,
        Guid? importSessionId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            if (moduleType == TransactionModuleType.TaxAdjustmentEntry)
            {
                var uploadResult = await _taxAdjustmentImportSessionService.StoreWorkbookAsync(
                    importSessionId,
                    payGroupId,
                    wageFrom,
                    wageTo,
                    file,
                    HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                    cancellationToken).ConfigureAwait(false);

                Response.Headers["X-PayTrak-Import-SessionId"] = uploadResult.SessionId.ToString();
                Response.Headers["X-PayTrak-Import-WorkbookVersionId"] = uploadResult.WorkbookVersionId.ToString();
                Response.Headers["X-PayTrak-Import-WorkbookVersionNumber"] = uploadResult.VersionNumber.ToString(CultureInfo.InvariantCulture);
                Response.Headers["X-PayTrak-Import-WorkbookFileName"] = uploadResult.OriginalFileName;
            }

            var result = await _importGridService.BuildPreviewAsync(new TransactionImportPreviewRequestDto
            {
                ModuleType = moduleType,
                PayGroupId = payGroupId,
                WageDateFrom = wageFrom,
                WageDateTo = wageTo
            }, file, cancellationToken).ConfigureAwait(false);

            if (result.Messages.Count > 0)
            {
                Response.Headers["X-PayTrak-Import-Message"] = string.Join(" ", result.Messages);
            }

            return PartialView("Partials/_TransactionGrid", MapGrid(result.Grid, supportsInlineEditing: true));
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction import workbook failed for module {ModuleType} and pay group {PayGroupId}", moduleType, payGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to prepare the import preview."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetPayGroup(int payGroupId)
    {
        try
        {
            var result = await _operationalContextService.ResolveAsync(new OperationalContextRequest
            {
                WorkspaceName = "TransactionWorkspace",
                PayGroupId = payGroupId,
                ExecutionMode = OperationalExecutionMode.View
            });

            if (result.PayGroup is null)
            {
                return NotFound(new OperationResultDto<TransactionPayGroupDetailViewModel>
                {
                    Success = false,
                    Message = "Pay group not found."
                });
            }

            return Json(new OperationResultDto<TransactionPayGroupDetailViewModel>
            {
                Success = true,
                Message = "Pay group details loaded successfully.",
                Data = MapPayGroupDetail(result)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction pay group lookup failed for pay group {PayGroupId}", payGroupId);
            return StatusCode(500, new OperationResultDto<TransactionPayGroupDetailViewModel>
            {
                Success = false,
                Message = "Unable to load pay group details."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees(
        TransactionModuleType moduleType,
        int payGroupId,
        string? searchText,
        TransactionEntryMode entryMode,
        DateTime? wageFrom,
        DateTime? wageTo,
        CancellationToken cancellationToken)
    {
        try
        {
            var employees = await _employeeService.GetEmployeesAsync(
                moduleType,
                new TransactionFilterDto
                {
                    PayGroupId = payGroupId,
                    SearchText = searchText,
                    EntryMode = entryMode,
                    WageFrom = wageFrom,
                    WageTo = wageTo
                },
                cancellationToken);

            var viewModel = employees.Select(MapEmployee).ToList();
            return Json(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = true,
                Message = "Employees loaded successfully.",
                Data = viewModel
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Transaction employee lookup validation failed for module {ModuleType} and pay group {PayGroupId}", moduleType, payGroupId);
            return BadRequest(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = ex.Message,
                Data = []
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction employee lookup failed for module {ModuleType} and pay group {PayGroupId}", moduleType, payGroupId);
            return StatusCode(500, new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = "Unable to load employees.",
                Data = []
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSelection([FromBody] TransactionSelectionSaveRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _selectionService.SaveAsync(
                MapSelectionSaveRequest(request),
                cancellationToken);

            return Json(result);
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Transaction selection save validation failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction selection save failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to save selected employees."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoadSelection([FromBody] TransactionSelectionLoadRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var employees = await _selectionService.LoadAsync(
                MapSelectionLoadRequest(request),
                cancellationToken);

            return Json(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = true,
                Message = "Saved employee selections loaded successfully.",
                Data = employees.Select(MapEmployee).ToList()
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Transaction selection load validation failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return BadRequest(new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = ex.Message,
                Data = []
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction selection load failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return StatusCode(500, new OperationResultDto<List<TransactionEmployeeViewModel>>
            {
                Success = false,
                Message = "Unable to load saved employee selections.",
                Data = []
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearSelection([FromBody] TransactionSelectionLoadRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _selectionService.ClearAsync(
                MapSelectionLoadRequest(request),
                cancellationToken);

            return Json(result);
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Transaction selection clear validation failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction selection clear failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to clear selected employees."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retrieve([FromBody] TransactionGridRequestViewModel request, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = "Retrieve request is required."
            });
        }

        try
        {
            var grid = await _workspaceService.LoadGridAsync(
                (TransactionModuleType)request.ModuleType,
                MapGridFilter(request),
                request.EmployeeCodes,
                cancellationToken);

            var configuration = await _workspaceService.BuildWorkspaceAsync((TransactionModuleType)request.ModuleType, cancellationToken);
            return PartialView("Partials/_TransactionGrid", MapGrid(grid, configuration.SupportsInlineEditing));
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Transaction grid retrieval validation failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction grid retrieval failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to load transaction details."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] TransactionSaveRequestDto request, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest(new TransactionSaveResultDto
            {
                Success = false,
                Message = "Save request is required."
            });
        }

        try
        {
            var operationContext = new TransactionSaveOperationContextDto
            {
                UserName = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                ModuleType = request.ModuleType,
                PayGroupId = request.PayGroupId,
                RequestedRowCount = request.Rows.Count
            };

            var result = await _saveService.SaveAsync(request, operationContext, cancellationToken);

            if (result.Success
                && request.ModuleType == (int)TransactionModuleType.TaxAdjustmentEntry
                && request.ImportSessionId.HasValue
                && request.ImportWorkbookVersionId.HasValue)
            {
                await _taxAdjustmentImportSessionService.MarkCommittedAsync(
                    request.ImportSessionId.Value,
                    request.ImportWorkbookVersionId.Value,
                    cancellationToken).ConfigureAwait(false);
            }

            return Json(result);
        }
        catch (DataAccessException ex)
        {
            _logger.LogError(ex, "Transaction save data access failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return StatusCode(500, new TransactionSaveResultDto
            {
                Success = false,
                Message = "Unable to save transaction details."
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Transaction save validation failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return BadRequest(new TransactionSaveResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction save failed for module {ModuleType} and pay group {PayGroupId}", request.ModuleType, request.PayGroupId);
            return StatusCode(500, new TransactionSaveResultDto
            {
                Success = false,
                Message = "Unable to save transaction details."
            });
        }
    }

    private static TransactionModuleConfigurationViewModel MapConfiguration(TransactionModuleConfigurationDto dto)
    {
        return new TransactionModuleConfigurationViewModel
        {
            ModuleType = (int)dto.ModuleType,
            Title = dto.Title,
            ComponentTypeId = dto.ComponentTypeId,
            CalculationTypeId = dto.CalculationTypeId,
            DataSourceKind = (int)dto.DataSourceKind,
            SupportsEmployeeSelection = dto.SupportsEmployeeSelection,
            SupportsSaveSelection = dto.SupportsSaveSelection,
            SupportsLoadSelection = dto.SupportsLoadSelection,
            SupportsGridRetrieval = dto.SupportsGridRetrieval,
            SupportsGridSave = dto.SupportsGridSave,
            SupportsInlineEditing = dto.SupportsInlineEditing,
            SupportsImportWorkflow = dto.SupportsImportWorkflow,
            SupportsDirectPersistence = dto.SupportsDirectPersistence,
            SupportsDraftWorkflow = dto.SupportsDraftWorkflow,
            SupportsApprovalWorkflow = dto.SupportsApprovalWorkflow,
            SupportsRevisionMode = dto.SupportsRevisionMode,
            SupportsStaging = dto.SupportsStaging,
            VariableTableName = dto.VariableTableName,
            PeriodFromLabel = dto.PeriodFromLabel,
            PeriodToLabel = dto.PeriodToLabel,
            PeriodInputsReadOnly = dto.PeriodInputsReadOnly,
            PeriodManagedByPayGroup = dto.PeriodManagedByPayGroup
        };
    }

    private static TransactionFilterViewModel MapFilter(TransactionFilterDto dto)
    {
        return new TransactionFilterViewModel
        {
            PayGroupId = dto.PayGroupId,
            SearchText = dto.SearchText,
            EntryMode = (int)dto.EntryMode,
            WageFrom = dto.WageFrom,
            WageTo = dto.WageTo
        };
    }

    private static TransactionEmployeeViewModel MapEmployee(TransactionEmployeeDto dto)
    {
        return new TransactionEmployeeViewModel
        {
            Id = dto.Id,
            EmployeeCode = dto.EmployeeCode,
            EmployeeName = dto.EmployeeName,
            IsSelected = dto.IsSelected
        };
    }

    private static TransactionSelectionSaveRequestDto MapSelectionSaveRequest(TransactionSelectionSaveRequestViewModel request)
    {
        return new TransactionSelectionSaveRequestDto
        {
            ModuleType = (TransactionModuleType)request.ModuleType,
            PayGroupId = request.PayGroupId,
            EmployeeCodes = request.EmployeeCodes
        };
    }

    private static TransactionSelectionLoadRequestDto MapSelectionLoadRequest(TransactionSelectionLoadRequestViewModel request)
    {
        return new TransactionSelectionLoadRequestDto
        {
            ModuleType = (TransactionModuleType)request.ModuleType,
            PayGroupId = request.PayGroupId
        };
    }

    private static TransactionFilterDto MapGridFilter(TransactionGridRequestViewModel request)
    {
        return new TransactionFilterDto
        {
            PayGroupId = request.PayGroupId,
            EntryMode = (TransactionEntryMode)request.EntryMode,
            WageFrom = request.WageFrom,
            WageTo = request.WageTo
        };
    }

    private static TransactionGridViewModel MapGrid(TransactionGridResultDto dto, bool supportsInlineEditing)
    {
        return new TransactionGridViewModel
        {
            Columns = dto.Columns
                .OrderBy(column => column.DisplayOrder)
                .Select(column => new TransactionGridColumnViewModel
                {
                    ColumnKey = column.ColumnKey,
                    HeaderText = column.HeaderText,
                    DataType = column.DataType,
                    IsEditable = column.IsEditable,
                    DisplayOrder = column.DisplayOrder,
                    Width = column.Width,
                    ComponentCode = column.ComponentCode,
                    ComponentTypeId = column.ComponentTypeId,
                    IsFrozen = column.IsFrozen,
                    IsSystemColumn = column.IsSystemColumn,
                    EditorType = column.EditorType,
                    IsRequired = column.IsRequired,
                    DecimalPrecision = column.DecimalPrecision,
                    MinValue = column.MinValue,
                    MaxValue = column.MaxValue
                })
                .ToList(),
            Rows = dto.Rows.Select(row => new TransactionGridRowViewModel
            {
                RowId = row.RowId,
                EmployeeCode = row.EmployeeCode,
                EmployeeName = row.EmployeeName,
                IsDirty = row.IsDirty,
                Cells = row.Cells.ToDictionary(
                    item => item.Key,
                    item => new TransactionGridCellViewModel
                    {
                        CellId = item.Value.CellId,
                        ColumnKey = item.Value.ColumnKey,
                        RawValue = FormatObjectValue(item.Value.Value),
                        OriginalValue = FormatObjectValue(item.Value.OriginalValue),
                        DisplayValue = item.Value.DisplayValue,
                        IsDirty = item.Value.IsDirty,
                        ValidationErrors = item.Value.ValidationErrors.ToList()
                    },
                    StringComparer.OrdinalIgnoreCase)
            }).ToList(),
            TotalRows = dto.TotalRows,
            HasDirtyRows = dto.HasDirtyRows,
            DirtyRowCount = dto.DirtyRowCount,
            SupportsInlineEditing = supportsInlineEditing
        };
    }

    private static string FormatObjectValue(object? value)
    {
        return value switch
        {
            null => string.Empty,
            DateTime dateTimeValue => dateTimeValue.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
        };
    }

    private static string ResolveNavigationSection(bool importMode, string? navigationSection)
    {
        if (string.Equals(navigationSection, "Utilities", StringComparison.OrdinalIgnoreCase))
        {
            return "Utilities";
        }

        return importMode ? "Import" : "Transactions";
    }

    private static TransactionPayGroupDetailViewModel MapPayGroupDetail(OperationalContextResolutionResult result)
    {
        return new TransactionPayGroupDetailViewModel
        {
            Id = result.PayGroup?.Id ?? 0,
            Name = result.PayGroup?.Name ?? string.Empty,
            ShortName = result.PayGroup?.ShortName ?? string.Empty,
            WageDateFrom = ResolvePayGroupDate(result.Context.WagePeriod.FromDate, result.PayGroup?.WageDateFrom),
            WageDateTo = ResolvePayGroupDate(result.Context.WagePeriod.ToDate, result.PayGroup?.WageDateTo)
        };
    }

    private static string ResolvePayGroupDate(DateTime? resolvedDate, string? rawDate)
    {
        if (resolvedDate.HasValue)
        {
            return resolvedDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        if (string.IsNullOrWhiteSpace(rawDate))
        {
            return string.Empty;
        }

        var trimmedValue = rawDate.Trim();
        var supportedFormats = new[]
        {
            "dd-MM-yyyy",
            "d-M-yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "dd-MMM-yyyy",
            "d-MMM-yyyy",
            "dd-MM-yyyy HH:mm:ss",
            "d-M-yyyy HH:mm:ss",
            "dd/MM/yyyy HH:mm:ss",
            "d/M/yyyy HH:mm:ss",
            "M/d/yyyy h:mm:ss tt",
            "MM/dd/yyyy h:mm:ss tt",
            "dd-MM-yyyy h:mm:ss tt",
            "dd/MM/yyyy h:mm:ss tt"
        };

        if (DateTime.TryParseExact(
            trimmedValue,
            supportedFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsedExact))
        {
            return parsedExact.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        if (DateTime.TryParse(trimmedValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedInvariant))
        {
            return parsedInvariant.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        if (DateTime.TryParse(trimmedValue, CultureInfo.GetCultureInfo("en-GB"), DateTimeStyles.None, out var parsedEnGb))
        {
            return parsedEnGb.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        if (DateTime.TryParse(trimmedValue, CultureInfo.CurrentCulture, DateTimeStyles.None, out var parsedCurrentCulture))
        {
            return parsedCurrentCulture.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        return string.Empty;
    }
}
