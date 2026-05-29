using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;
using System.Globalization;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TransactionSaveValidator : ITransactionSaveValidator
{
    private readonly ITransactionModuleResolver _moduleResolver;
    private readonly ITransactionComponentRepository _componentRepository;
    private readonly ITaxWorkspaceRepository _taxWorkspaceRepository;

    public TransactionSaveValidator(
        ITransactionModuleResolver moduleResolver,
        ITransactionComponentRepository componentRepository,
        ITaxWorkspaceRepository taxWorkspaceRepository)
    {
        _moduleResolver = moduleResolver;
        _componentRepository = componentRepository;
        _taxWorkspaceRepository = taxWorkspaceRepository;
    }

    public async Task<List<TransactionValidationResultDto>> ValidateAsync(
        TransactionSaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<TransactionValidationResultDto>();
        var moduleType = (TransactionModuleType)request.ModuleType;
        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, moduleType);
        TransactionServiceGuard.EnsureSupportsGridSave(configuration);
        TransactionServiceGuard.EnsureTransactionSaveRequest(request);

        var componentMap = await LoadComponentMapAsync(configuration, request.PayGroupId, cancellationToken);

        foreach (var row in request.Rows)
        {
            ValidateRow(request, row, componentMap, errors);
        }

        return errors;
    }

    private static void ValidateRow(
        TransactionSaveRequestDto request,
        TransactionSaveRowDto row,
        IReadOnlyDictionary<string, TransactionComponentRecord> componentMap,
        ICollection<TransactionValidationResultDto> errors)
    {
        if (string.IsNullOrWhiteSpace(row.RowId))
        {
            errors.Add(CreateError(row.RowId, string.Empty, "Row identity is required."));
        }

        if (string.IsNullOrWhiteSpace(row.EmployeeCode))
        {
            errors.Add(CreateError(row.RowId, string.Empty, "Employee code is required."));
        }

        if (row.PayGroupId != request.PayGroupId)
        {
            errors.Add(CreateError(row.RowId, string.Empty, "Row pay group does not match the save request."));
        }

        if (row.WageDateFrom != request.WageDateFrom || row.WageDateTo != request.WageDateTo)
        {
            errors.Add(CreateError(row.RowId, string.Empty, "Row wage period does not match the save request."));
        }

        if (row.Cells.Count == 0)
        {
            errors.Add(CreateError(row.RowId, string.Empty, "At least one transaction value is required for each dirty row."));
            return;
        }

        foreach (var cell in row.Cells)
        {
            ValidateCell(row.RowId, cell, componentMap, errors);
        }
    }

    private static void ValidateCell(
        string rowId,
        TransactionSaveCellDto cell,
        IReadOnlyDictionary<string, TransactionComponentRecord> componentMap,
        ICollection<TransactionValidationResultDto> errors)
    {
        if (string.IsNullOrWhiteSpace(cell.ColumnKey))
        {
            errors.Add(CreateError(rowId, string.Empty, "Column key is required."));
            return;
        }

        if (!componentMap.TryGetValue(cell.ColumnKey, out var component))
        {
            errors.Add(CreateError(rowId, cell.ColumnKey, "Transaction component is not valid for this pay group."));
            return;
        }

        if (component.DataTypeId == 1)
        {
            ValidateDecimalCell(rowId, cell, errors);
        }
    }

    private static void ValidateDecimalCell(
        string rowId,
        TransactionSaveCellDto cell,
        ICollection<TransactionValidationResultDto> errors)
    {
        var rawValue = Convert.ToString(cell.CurrentValue)?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return;
        }

        if (!decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var numericValue))
        {
            errors.Add(CreateError(rowId, cell.ColumnKey, "Enter a valid numeric value."));
            return;
        }

        if (CountFractionDigits(rawValue) > 2)
        {
            errors.Add(CreateError(rowId, cell.ColumnKey, "Maximum 2 decimal places are allowed."));
        }

        if (numericValue < 0)
        {
            errors.Add(CreateError(rowId, cell.ColumnKey, "Value cannot be less than 0.00."));
        }
    }

    private async Task<Dictionary<string, TransactionComponentRecord>> LoadComponentMapAsync(
        TransactionModuleConfigurationDto configuration,
        int payGroupId,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<TransactionComponentRecord> components = configuration.DataSourceKind switch
        {
            TransactionDataSourceKind.TaxAdjustmentEntry => await _taxWorkspaceRepository.GetTaxAdjustmentComponentsAsync(cancellationToken).ConfigureAwait(false),
            _ => await _componentRepository.GetComponentsAsync(
                payGroupId,
                configuration.ComponentTypeId,
                configuration.CalculationTypeId,
                cancellationToken).ConfigureAwait(false)
        };

        return components.ToDictionary(item => item.ColumnKey, StringComparer.OrdinalIgnoreCase);
    }

    private static int CountFractionDigits(string value)
    {
        var parts = value.Split('.');
        return parts.Length == 2 ? parts[1].Length : 0;
    }

    private static TransactionValidationResultDto CreateError(
        string rowId,
        string columnKey,
        string errorMessage)
    {
        return new TransactionValidationResultDto
        {
            RowId = rowId,
            ColumnKey = columnKey,
            ErrorMessage = errorMessage
        };
    }
}
