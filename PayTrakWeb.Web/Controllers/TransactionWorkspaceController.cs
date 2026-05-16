using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Business.Dtos.Transactions.Save;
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
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<TransactionWorkspaceController> _logger;

    public TransactionWorkspaceController(
        ITransactionWorkspaceService workspaceService,
        ITransactionEmployeeService employeeService,
        ITransactionSelectionService selectionService,
        ITransactionSaveService saveService,
        IPayGroupService payGroupService,
        ILogger<TransactionWorkspaceController> logger)
    {
        _workspaceService = workspaceService;
        _employeeService = employeeService;
        _selectionService = selectionService;
        _saveService = saveService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(TransactionModuleType moduleType, CancellationToken cancellationToken)
    {
        var workspace = await _workspaceService.BuildWorkspaceAsync(moduleType, cancellationToken);
        var payGroups = await _payGroupService.GetAllAsync();

        var model = new TransactionWorkspaceViewModel
        {
            Title = workspace.Configuration.Title,
            Section = "Transactions",
            Configuration = MapConfiguration(workspace.Configuration),
            Filter = MapFilter(workspace.Filter),
            Employees = workspace.Employees.Select(MapEmployee).ToList(),
            TotalRecords = workspace.TotalRecords,
            SelectedRecords = workspace.SelectedRecords,
            HasDirtyRows = workspace.HasDirtyRows,
            DirtyRowCount = workspace.DirtyRowCount,
            GridStateSnapshotJson = workspace.GridStateSnapshotJson,
            Grid = MapGrid(workspace.Grid),
            PayGroups = payGroups
                .Select(item => new TransactionPayGroupOptionViewModel
                {
                    Id = item.Id,
                    Name = item.ShortName,
                    ShortName = item.ShortName
                })
                .ToList()
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetPayGroup(int payGroupId)
    {
        try
        {
            var payGroup = await _payGroupService.GetByIdAsync(payGroupId);
            if (payGroup is null)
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
                Data = new TransactionPayGroupDetailViewModel
                {
                    Id = payGroup.Id,
                    Name = payGroup.Name,
                    ShortName = payGroup.ShortName,
                    WageDateFrom = payGroup.WageDateFrom,
                    WageDateTo = payGroup.WageDateTo
                }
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
        try
        {
            var grid = await _workspaceService.LoadGridAsync(
                (TransactionModuleType)request.ModuleType,
                MapGridFilter(request),
                request.EmployeeCodes,
                cancellationToken);

            return PartialView("Partials/_TransactionGrid", MapGrid(grid));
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
            var result = await _saveService.SaveAsync(request, cancellationToken);
            return Json(result);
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
            VariableTableName = dto.VariableTableName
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

    private static TransactionGridViewModel MapGrid(TransactionGridResultDto dto)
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
            DirtyRowCount = dto.DirtyRowCount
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
}
