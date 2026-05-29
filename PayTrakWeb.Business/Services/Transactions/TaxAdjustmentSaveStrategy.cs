using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Operations;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;
using System.Globalization;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TaxAdjustmentSaveStrategy : ITransactionSaveStrategy
{
    private readonly ITaxWorkspaceRepository _repository;

    public TaxAdjustmentSaveStrategy(ITaxWorkspaceRepository repository)
    {
        _repository = repository;
    }

    public bool CanHandle(TransactionModuleConfigurationDto configuration)
    {
        return configuration.DataSourceKind == TransactionDataSourceKind.TaxAdjustmentEntry
            && configuration.SupportsGridSave;
    }

    public async Task<TransactionSaveResultDto> SaveAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionSaveRequestDto request,
        TransactionSaveOperationContextDto operationContext,
        CancellationToken cancellationToken = default)
    {
        var allowedComponents = await _repository.GetTaxAdjustmentComponentsAsync(cancellationToken).ConfigureAwait(false);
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

        var savedRows = await _repository.SaveTaxAdjustmentRowsAsync(rows, operationContext.OperationId, cancellationToken).ConfigureAwait(false);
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
                .Select(cell => new TransactionPersistenceCell
                {
                    ColumnKey = cell.ColumnKey,
                    OriginalValue = NormalizeValue(cell.OriginalValue),
                    CurrentValue = NormalizeValue(cell.CurrentValue)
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

    private static object NormalizeValue(object? value)
    {
        var rawValue = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return 0m;
        }

        return decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var decimalValue)
            ? decimalValue
            : 0m;
    }
}
