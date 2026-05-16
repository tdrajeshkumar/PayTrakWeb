using System.Globalization;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions.Components;
using PayTrakWeb.Business.Dtos.Transactions.Grid;

namespace PayTrakWeb.Business.Services;

public sealed class TransactionGridBuilder : ITransactionGridBuilder
{
    private const string EmployeeCodeColumnKey = "EmployeeCode";
    private const string EmployeeNameColumnKey = "EmployeeName";
    private readonly ITransactionGridIdentityProvider _identityProvider;

    public TransactionGridBuilder(ITransactionGridIdentityProvider identityProvider)
    {
        _identityProvider = identityProvider;
    }

    public TransactionGridResultDto Build(TransactionRetrievalResultDto retrievalResult)
    {
        var columns = BuildColumns(retrievalResult.Components);
        var rows = retrievalResult.Rows
            .Select(row => BuildRow(row, retrievalResult))
            .ToList();

        return new TransactionGridResultDto
        {
            Columns = columns,
            Rows = rows,
            TotalRows = rows.Count,
            HasDirtyRows = false,
            DirtyRowCount = 0
        };
    }

    private static List<TransactionGridColumnDto> BuildColumns(IReadOnlyCollection<TransactionComponentDto> components)
    {
        var columns = new List<TransactionGridColumnDto>
        {
            new()
            {
                ColumnKey = EmployeeCodeColumnKey,
                HeaderText = "Employee Code",
                DataType = "string",
                IsEditable = false,
                DisplayOrder = 0,
                Width = 160,
                ComponentCode = EmployeeCodeColumnKey,
                ComponentTypeId = 0,
                IsFrozen = true,
                IsSystemColumn = true,
                EditorType = "text"
            },
            new()
            {
                ColumnKey = EmployeeNameColumnKey,
                HeaderText = "Employee Name",
                DataType = "string",
                IsEditable = false,
                DisplayOrder = 1,
                Width = 240,
                ComponentCode = EmployeeNameColumnKey,
                ComponentTypeId = 0,
                IsFrozen = true,
                IsSystemColumn = true,
                EditorType = "text"
            }
        };

        columns.AddRange(components
            .OrderBy(component => component.DisplayOrder)
            .Select(component => new TransactionGridColumnDto
            {
                ColumnKey = component.ColumnKey,
                HeaderText = component.HeaderText,
                DataType = ResolveDataType(component.DataTypeId),
                IsEditable = true,
                DisplayOrder = component.DisplayOrder + columns.Count,
                Width = 140,
                ComponentCode = component.ComponentCode,
                ComponentTypeId = component.ComponentTypeId,
                IsFrozen = false,
                IsSystemColumn = false,
                EditorType = ResolveEditorType(component.DataTypeId),
                IsRequired = false,
                DecimalPrecision = ResolveDecimalPrecision(component.DataTypeId),
                MinValue = ResolveMinValue(component.DataTypeId),
                MaxValue = null
            }));

        return columns;
    }

    private TransactionGridRowDto BuildRow(
        TransactionGridRawRowDto row,
        TransactionRetrievalResultDto retrievalResult)
    {
        var values = row.Values;
        var employeeCode = ReadValue(values, "EmpCode", "EmployeeCode");
        var employeeName = ReadValue(values, "Name", "EmpName", "EmployeeName");
        var rowId = _identityProvider.CreateRowId(
            retrievalResult.ModuleKey,
            retrievalResult.PayGroupId,
            employeeCode);
        var cells = new Dictionary<string, TransactionGridCellDto>(StringComparer.OrdinalIgnoreCase)
        {
            [EmployeeCodeColumnKey] = CreateCell(rowId, EmployeeCodeColumnKey, employeeCode),
            [EmployeeNameColumnKey] = CreateCell(rowId, EmployeeNameColumnKey, employeeName)
        };

        foreach (var component in retrievalResult.Components.OrderBy(item => item.DisplayOrder))
        {
            values.TryGetValue(component.ColumnKey, out var value);
            cells[component.ColumnKey] = CreateCell(rowId, component.ColumnKey, value);
        }

        return new TransactionGridRowDto
        {
            RowId = rowId,
            EmployeeCode = employeeCode,
            EmployeeName = employeeName,
            IsDirty = false,
            Cells = cells
        };
    }

    private TransactionGridCellDto CreateCell(string rowId, string columnKey, object? value)
    {
        return new TransactionGridCellDto
        {
            CellId = _identityProvider.CreateCellId(rowId, columnKey),
            ColumnKey = columnKey,
            Value = value,
            OriginalValue = value,
            DisplayValue = FormatValue(value),
            IsDirty = false,
            ValidationErrors = []
        };
    }

    private static string ReadValue(
        IReadOnlyDictionary<string, object?> values,
        params string[] candidateKeys)
    {
        foreach (var key in candidateKeys)
        {
            if (values.TryGetValue(key, out var value))
            {
                return value?.ToString()?.Trim() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static string FormatValue(object? value)
    {
        return value switch
        {
            null => string.Empty,
            decimal decimalValue => decimalValue.ToString("0.##", CultureInfo.InvariantCulture),
            double doubleValue => doubleValue.ToString("0.##", CultureInfo.InvariantCulture),
            float floatValue => floatValue.ToString("0.##", CultureInfo.InvariantCulture),
            DateTime dateTimeValue => dateTimeValue.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
        };
    }

    private static string ResolveDataType(int dataTypeId)
    {
        return dataTypeId switch
        {
            1 => "number",
            2 => "string",
            3 => "date",
            _ => "number"
        };
    }

    private static string ResolveEditorType(int dataTypeId)
    {
        return dataTypeId switch
        {
            3 => "date",
            _ => "number"
        };
    }

    private static int ResolveDecimalPrecision(int dataTypeId)
    {
        return dataTypeId switch
        {
            3 => 0,
            _ => 2
        };
    }

    private static decimal? ResolveMinValue(int dataTypeId)
    {
        return dataTypeId switch
        {
            3 => null,
            _ => 0m
        };
    }
}
