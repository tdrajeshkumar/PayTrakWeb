using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TransactionImportGridService : ITransactionImportGridService
{
    private readonly ITransactionModuleResolver _moduleResolver;
    private readonly IEnumerable<ITransactionRetrievalStrategy> _retrievalStrategies;
    private readonly ITransactionGridBuilder _gridBuilder;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IHybridTransactionImportHost _hybridImportHost;
    private readonly ITaxWorkspaceRepository _taxWorkspaceRepository;
    private readonly ILogger<TransactionImportGridService> _logger;

    public TransactionImportGridService(
        ITransactionModuleResolver moduleResolver,
        IEnumerable<ITransactionRetrievalStrategy> retrievalStrategies,
        ITransactionGridBuilder gridBuilder,
        IExcelWorkbookParser workbookParser,
        IHybridTransactionImportHost hybridImportHost,
        ITaxWorkspaceRepository taxWorkspaceRepository,
        ILogger<TransactionImportGridService> logger)
    {
        _moduleResolver = moduleResolver;
        _retrievalStrategies = retrievalStrategies;
        _gridBuilder = gridBuilder;
        _workbookParser = workbookParser;
        _hybridImportHost = hybridImportHost;
        _taxWorkspaceRepository = taxWorkspaceRepository;
        _logger = logger;
    }

    public async Task<TransactionImportPreviewResultDto> BuildPreviewAsync(
        TransactionImportPreviewRequestDto request,
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request, file);

        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, request.ModuleType);
        var retrievalStrategy = _retrievalStrategies.FirstOrDefault(item => item.CanHandle(configuration))
            ?? throw new AppException($"No transaction retrieval strategy is registered for module '{request.ModuleType}'.");

        await using var stream = file.OpenReadStream();
        var workbook = await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
        if (workbook.Rows.Count == 0)
        {
            throw new AppException("The workbook does not contain any import rows.");
        }

        var normalizedWorkbookHeaders = workbook.Headers
            .Select(header => header.Trim())
            .Where(header => !string.IsNullOrWhiteSpace(header))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (request.ModuleType == TransactionModuleType.TaxAdjustmentEntry)
        {
            return await BuildTaxAdjustmentPreviewAsync(
                request,
                normalizedWorkbookHeaders,
                workbook.Rows,
                configuration,
                retrievalStrategy,
                employeeCodes: workbook.Rows
                    .Select(row => ReadCell(row, "EmpCode"))
                    .Where(code => !string.IsNullOrWhiteSpace(code))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                cancellationToken).ConfigureAwait(false);
        }

        var importType = ResolveImportType(request.ModuleType);

        var hostContext = await _hybridImportHost.LoadAsync(new HybridImportContextRequest
        {
            ImportType = importType,
            PayGroupId = request.PayGroupId,
            WageDateFrom = request.WageDateFrom,
            WageDateTo = request.WageDateTo
        }, cancellationToken).ConfigureAwait(false);

        ValidateHeaders(normalizedWorkbookHeaders, hostContext);

        var employeeCodes = workbook.Rows
            .Select(row => ReadCell(row, "EmpCode"))
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (employeeCodes.Count == 0)
        {
            throw new AppException("The workbook does not contain any employee codes.");
        }

        var retrieval = await retrievalStrategy.RetrieveSelectionAsync(
            configuration,
            new TransactionFilterDto
            {
                PayGroupId = request.PayGroupId,
                EntryMode = TransactionEntryMode.Selection,
                WageFrom = request.WageDateFrom,
                WageTo = request.WageDateTo
            },
            employeeCodes,
            cancellationToken).ConfigureAwait(false);

        var grid = _gridBuilder.Build(retrieval);
        var messages = ApplyWorkbookToGrid(grid, workbook.Rows, normalizedWorkbookHeaders, hostContext, employeeCodes);

        _logger.LogInformation(
            "Transaction import preview built ModuleType={ModuleType} PayGroupId={PayGroupId} WorkbookEmployees={WorkbookEmployees} GridRows={GridRows} DirtyRows={DirtyRows}",
            request.ModuleType,
            request.PayGroupId,
            employeeCodes.Count,
            grid.TotalRows,
            grid.DirtyRowCount);

        return new TransactionImportPreviewResultDto
        {
            Grid = grid,
            Messages = messages
        };
    }

    private async Task<TransactionImportPreviewResultDto> BuildTaxAdjustmentPreviewAsync(
        TransactionImportPreviewRequestDto request,
        IReadOnlyList<string> workbookHeaders,
        IReadOnlyList<Dictionary<string, object?>> workbookRows,
        TransactionModuleConfigurationDto configuration,
        ITransactionRetrievalStrategy retrievalStrategy,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken)
    {
        if (employeeCodes.Count == 0)
        {
            throw new AppException("The workbook does not contain any employee codes.");
        }

        var components = await _taxWorkspaceRepository.GetTaxAdjustmentComponentsAsync(cancellationToken).ConfigureAwait(false);
        var importableColumns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var component in components)
        {
            if (!string.IsNullOrWhiteSpace(component.ColumnKey))
            {
                importableColumns[component.ColumnKey] = component.ColumnKey;
            }

            if (!string.IsNullOrWhiteSpace(component.HeaderText))
            {
                importableColumns[component.HeaderText] = component.ColumnKey;
            }
        }

        ValidateTaxAdjustmentHeaders(workbookHeaders, importableColumns);

        var retrieval = await retrievalStrategy.RetrieveSelectionAsync(
            configuration,
            new TransactionFilterDto
            {
                PayGroupId = request.PayGroupId,
                EntryMode = TransactionEntryMode.Selection,
                WageFrom = request.WageDateFrom,
                WageTo = request.WageDateTo
            },
            employeeCodes,
            cancellationToken).ConfigureAwait(false);

        var grid = _gridBuilder.Build(retrieval);
        var messages = ApplyTaxAdjustmentWorkbookToGrid(grid, workbookRows, workbookHeaders, importableColumns, employeeCodes);

        _logger.LogInformation(
            "Tax adjustment import preview built PayGroupId={PayGroupId} WorkbookEmployees={WorkbookEmployees} GridRows={GridRows} DirtyRows={DirtyRows}",
            request.PayGroupId,
            employeeCodes.Count,
            grid.TotalRows,
            grid.DirtyRowCount);

        return new TransactionImportPreviewResultDto
        {
            Grid = grid,
            Messages = messages
        };
    }

    private static void ValidateRequest(TransactionImportPreviewRequestDto request, IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new AppException("Choose a workbook before uploading.");
        }

        if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("Only .xlsx workbooks are supported for variable salary import.");
        }

        TransactionServiceGuard.EnsurePayGroupSelected(request.PayGroupId);
        TransactionServiceGuard.EnsureWageDatesPresent(new TransactionFilterDto
        {
            PayGroupId = request.PayGroupId,
            WageFrom = request.WageDateFrom,
            WageTo = request.WageDateTo
        });
    }

    private static string ResolveImportType(TransactionModuleType moduleType)
    {
        return moduleType switch
        {
            TransactionModuleType.VariableEarning => ImportTypes.VariableEarning,
            TransactionModuleType.VariableDeduction => ImportTypes.VariableDeduction,
            TransactionModuleType.VariableOthers => ImportTypes.VariableOthers,
            _ => throw new AppException("Import mode is supported only for variable salary modules.")
        };
    }

    private static void ValidateHeaders(IReadOnlyCollection<string> workbookHeaders, HybridTransactionImportHostContext hostContext)
    {
        foreach (var requiredHeader in hostContext.Schema.RequiredHeaders)
        {
            if (!workbookHeaders.Contains(requiredHeader, StringComparer.OrdinalIgnoreCase))
            {
                throw new AppException($"The workbook is missing required header '{requiredHeader}'.");
            }
        }

        var unsupportedHeaders = workbookHeaders
            .Where(header => !hostContext.Schema.AllowedHeaders.Contains(header, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (unsupportedHeaders.Count > 0)
        {
            throw new AppException($"Unsupported headers found: {string.Join(", ", unsupportedHeaders)}.");
        }
    }

    private static void ValidateTaxAdjustmentHeaders(
        IReadOnlyCollection<string> workbookHeaders,
        IReadOnlyDictionary<string, string> importableColumns)
    {
        if (!workbookHeaders.Contains("EmpCode", StringComparer.OrdinalIgnoreCase))
        {
            throw new AppException("The workbook is missing required header 'EmpCode'.");
        }

        var unsupportedHeaders = workbookHeaders
            .Where(header => !string.Equals(header, "EmpCode", StringComparison.OrdinalIgnoreCase))
            .Where(header => !importableColumns.ContainsKey(header))
            .ToList();

        if (unsupportedHeaders.Count > 0)
        {
            throw new AppException($"Unsupported headers found: {string.Join(", ", unsupportedHeaders)}.");
        }
    }

    private static List<string> ApplyWorkbookToGrid(
        TransactionGridResultDto grid,
        IReadOnlyList<Dictionary<string, object?>> workbookRows,
        IReadOnlyCollection<string> workbookHeaders,
        HybridTransactionImportHostContext hostContext,
        IReadOnlyCollection<string> employeeCodes)
    {
        var messages = new List<string>();
        var rowByEmployeeCode = grid.Rows.ToDictionary(row => row.EmployeeCode, StringComparer.OrdinalIgnoreCase);
        var duplicateEmployeeCodes = workbookRows
            .Select(row => ReadCell(row, "EmpCode"))
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .GroupBy(code => code, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var importableColumns = hostContext.Schema.Columns
            .Where(column => column.IsDynamicComponent)
            .ToDictionary(column => column.HeaderText, column => column.ColumnKey, StringComparer.OrdinalIgnoreCase);

        foreach (var employeeCode in employeeCodes)
        {
            if (!rowByEmployeeCode.ContainsKey(employeeCode))
            {
                messages.Add($"Employee '{employeeCode}' was not returned for the selected pay group and wage period.");
            }
        }

        for (var index = 0; index < workbookRows.Count; index++)
        {
            var workbookRow = workbookRows[index];
            var rowNumber = index + 2;
            var employeeCode = ReadCell(workbookRow, "EmpCode");
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                messages.Add($"Row {rowNumber}: Employee code is required.");
                continue;
            }

            if (!rowByEmployeeCode.TryGetValue(employeeCode, out var gridRow))
            {
                continue;
            }

            if (duplicateEmployeeCodes.Contains(employeeCode))
            {
                AddCellError(gridRow, "EmployeeCode", "Duplicate employee code found in workbook.");
                continue;
            }

            foreach (var header in workbookHeaders.Where(header => !string.Equals(header, "EmpCode", StringComparison.OrdinalIgnoreCase)))
            {
                if (!importableColumns.TryGetValue(header, out var columnKey))
                {
                    continue;
                }

                var rawValue = ReadCell(workbookRow, header);
                if (string.IsNullOrWhiteSpace(rawValue))
                {
                    continue;
                }

                if (!gridRow.Cells.TryGetValue(columnKey, out var cell))
                {
                    continue;
                }

                if (!decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var numericValue))
                {
                    SetImportedCell(cell, rawValue, rawValue, true, $"Row {rowNumber}: enter a valid numeric value.");
                    gridRow.IsDirty = true;
                    continue;
                }

                if (numericValue < 0)
                {
                    SetImportedCell(cell, rawValue, rawValue, true, $"Row {rowNumber}: value cannot be less than 0.00.");
                    gridRow.IsDirty = true;
                    continue;
                }

                var normalized = numericValue.ToString("0.##", CultureInfo.InvariantCulture);
                var originalComparable = Convert.ToString(cell.OriginalValue, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
                var isDirty = !string.Equals(originalComparable, normalized, StringComparison.OrdinalIgnoreCase);
                SetImportedCell(cell, normalized, normalized, isDirty);
                if (isDirty)
                {
                    gridRow.IsDirty = true;
                }
            }
        }

        grid.DirtyRowCount = grid.Rows.Count(row => row.IsDirty);
        grid.HasDirtyRows = grid.DirtyRowCount > 0;
        return messages;
    }

    private static List<string> ApplyTaxAdjustmentWorkbookToGrid(
        TransactionGridResultDto grid,
        IReadOnlyList<Dictionary<string, object?>> workbookRows,
        IReadOnlyCollection<string> workbookHeaders,
        IReadOnlyDictionary<string, string> importableColumns,
        IReadOnlyCollection<string> employeeCodes)
    {
        var messages = new List<string>();
        var rowByEmployeeCode = grid.Rows.ToDictionary(row => row.EmployeeCode, StringComparer.OrdinalIgnoreCase);
        var duplicateEmployeeCodes = workbookRows
            .Select(row => ReadCell(row, "EmpCode"))
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .GroupBy(code => code, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var employeeCode in employeeCodes)
        {
            if (!rowByEmployeeCode.ContainsKey(employeeCode))
            {
                messages.Add($"Employee '{employeeCode}' was not returned for the selected pay group and financial year.");
            }
        }

        for (var index = 0; index < workbookRows.Count; index++)
        {
            var workbookRow = workbookRows[index];
            var rowNumber = index + 2;
            var employeeCode = ReadCell(workbookRow, "EmpCode");
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                messages.Add($"Row {rowNumber}: Employee code is required.");
                continue;
            }

            if (!rowByEmployeeCode.TryGetValue(employeeCode, out var gridRow))
            {
                continue;
            }

            if (duplicateEmployeeCodes.Contains(employeeCode))
            {
                AddCellError(gridRow, "EmployeeCode", "Duplicate employee code found in workbook.");
                continue;
            }

            foreach (var header in workbookHeaders.Where(header => !string.Equals(header, "EmpCode", StringComparison.OrdinalIgnoreCase)))
            {
                if (!importableColumns.TryGetValue(header, out var columnKey))
                {
                    continue;
                }

                var rawValue = ReadCell(workbookRow, header);
                if (string.IsNullOrWhiteSpace(rawValue))
                {
                    continue;
                }

                if (!gridRow.Cells.TryGetValue(columnKey, out var cell))
                {
                    continue;
                }

                if (!decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var numericValue))
                {
                    SetImportedCell(cell, rawValue, rawValue, true, $"Row {rowNumber}: enter a valid numeric value.");
                    gridRow.IsDirty = true;
                    continue;
                }

                var normalized = numericValue.ToString("0.##", CultureInfo.InvariantCulture);
                var originalComparable = Convert.ToString(cell.OriginalValue, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
                var isDirty = !string.Equals(originalComparable, normalized, StringComparison.OrdinalIgnoreCase);
                SetImportedCell(cell, normalized, normalized, isDirty);
                if (isDirty)
                {
                    gridRow.IsDirty = true;
                }
            }
        }

        grid.DirtyRowCount = grid.Rows.Count(row => row.IsDirty);
        grid.HasDirtyRows = grid.DirtyRowCount > 0;
        return messages;
    }

    private static void SetImportedCell(
        TransactionGridCellDto cell,
        object? value,
        string displayValue,
        bool isDirty,
        string? validationError = null)
    {
        cell.Value = value;
        cell.DisplayValue = displayValue;
        cell.IsDirty = isDirty;
        cell.ValidationErrors = string.IsNullOrWhiteSpace(validationError) ? [] : [validationError];
    }

    private static void AddCellError(TransactionGridRowDto row, string columnKey, string error)
    {
        if (!row.Cells.TryGetValue(columnKey, out var cell))
        {
            return;
        }

        cell.ValidationErrors = [error];
    }

    private static string ReadCell(IReadOnlyDictionary<string, object?> row, string key)
    {
        return row.TryGetValue(key, out var value)
            ? Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
            : string.Empty;
    }
}
