using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Operations;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;
using System.Globalization;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class SalaryDetailsSaveStrategy : ITransactionSaveStrategy
{
    private readonly ITransactionComponentRepository _componentRepository;
    private readonly ITransactionSaveRepository _saveRepository;

    public SalaryDetailsSaveStrategy(
        ITransactionComponentRepository componentRepository,
        ITransactionSaveRepository saveRepository)
    {
        _componentRepository = componentRepository;
        _saveRepository = saveRepository;
    }

    public bool CanHandle(TransactionModuleConfigurationDto configuration)
    {
        return configuration.DataSourceKind == TransactionDataSourceKind.SalaryDetails
            && configuration.SupportsGridSave
            && !string.IsNullOrWhiteSpace(configuration.VariableTableName);
    }

    public async Task<TransactionSaveResultDto> SaveAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionSaveRequestDto request,
        TransactionSaveOperationContextDto operationContext,
        CancellationToken cancellationToken = default)
    {
        var allowedComponents = await _componentRepository.GetComponentsAsync(
            request.PayGroupId,
            configuration.ComponentTypeId,
            configuration.CalculationTypeId,
            cancellationToken);

        var componentMap = allowedComponents.ToDictionary(item => item.ColumnKey, StringComparer.OrdinalIgnoreCase);
        var rows = request.Rows
            .Select(row => MapRow(row, componentMap))
            .Where(row => row.Cells.Count > 0)
            .ToList();

        if (rows.Count == 0)
        {
            return new TransactionSaveResultDto
            {
                Success = true,
                SavedRows = 0,
                Message = "No dirty rows were found to save."
            };
        }

        var savedRows = await _saveRepository.SaveVariableTransactionsAsync(
            configuration.VariableTableName!,
            rows,
            operationContext.OperationId,
            cancellationToken);

        return new TransactionSaveResultDto
        {
            Success = true,
            SavedRows = savedRows,
            RowResults = rows.Select(row => new TransactionSaveRowResultDto
            {
                RowId = row.RowId,
                EmployeeCode = row.EmployeeCode,
                Success = true
            }).ToList(),
            Message = $"{savedRows} dirty row(s) saved successfully."
        };
    }

    private static TransactionPersistenceRow MapRow(
        TransactionSaveRowDto row,
        IReadOnlyDictionary<string, TransactionComponentRecord> componentMap)
    {
        return new TransactionPersistenceRow
        {
            RowId = row.RowId,
            EmployeeCode = row.EmployeeCode,
            PayGroupId = row.PayGroupId,
            WageDateFrom = row.WageDateFrom,
            WageDateTo = row.WageDateTo,
            RowVersion = DecodeRowVersion(row.RowVersion),
            LastModifiedOn = row.LastModifiedOn,
            Cells = row.Cells
                .Where(cell => componentMap.ContainsKey(cell.ColumnKey))
                .OrderBy(cell => componentMap[cell.ColumnKey].DisplayOrder)
                .Select(cell =>
                {
                    var component = componentMap[cell.ColumnKey];
                    return new TransactionPersistenceCell
                    {
                        ColumnKey = cell.ColumnKey,
                        OriginalValue = NormalizeValue(cell.OriginalValue, component),
                        CurrentValue = NormalizeValue(cell.CurrentValue, component)
                    };
                })
                .ToList()
        };
    }

    private static byte[]? DecodeRowVersion(string? rowVersion)
    {
        if (string.IsNullOrWhiteSpace(rowVersion))
        {
            return null;
        }

        try
        {
            return Convert.FromBase64String(rowVersion);
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static object? NormalizeValue(object? value, TransactionComponentRecord component)
    {
        var rawValue = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return DBNull.Value;
        }

        return component.DataTypeId switch
        {
            1 when decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var decimalValue) => decimalValue,
            3 when DateTime.TryParse(rawValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateValue) => dateValue,
            _ => rawValue
        };
    }
}
