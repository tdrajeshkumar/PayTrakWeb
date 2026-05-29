using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Components;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Services;

public sealed class TaxAdjustmentRetrievalStrategy : ITransactionRetrievalStrategy
{
    private readonly ITaxWorkspaceRepository _repository;

    public TaxAdjustmentRetrievalStrategy(ITaxWorkspaceRepository repository)
    {
        _repository = repository;
    }

    public bool CanHandle(TransactionModuleConfigurationDto configuration)
    {
        return configuration.DataSourceKind == TransactionDataSourceKind.TaxAdjustmentEntry
            && configuration.SupportsGridRetrieval;
    }

    public Task<TransactionRetrievalResultDto> RetrieveAllAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        return RetrieveAsync(configuration, filter, [], cancellationToken);
    }

    public Task<TransactionRetrievalResultDto> RetrieveSelectionAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        return RetrieveAsync(configuration, filter, employeeCodes, cancellationToken);
    }

    private async Task<TransactionRetrievalResultDto> RetrieveAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken)
    {
        var components = await _repository.GetTaxAdjustmentComponentsAsync(cancellationToken).ConfigureAwait(false);
        var rows = await _repository.GetTaxAdjustmentRowsAsync(
            filter.PayGroupId,
            filter.WageFrom!.Value,
            filter.WageTo!.Value,
            employeeCodes,
            cancellationToken).ConfigureAwait(false);

        return new TransactionRetrievalResultDto
        {
            ModuleKey = configuration.ModuleType.ToString(),
            PayGroupId = filter.PayGroupId,
            Components = components.Select(component => new TransactionComponentDto
            {
                ColumnKey = component.ColumnKey,
                HeaderText = component.HeaderText,
                ComponentCode = component.ComponentCode,
                ComponentTypeId = component.ComponentTypeId,
                DisplayOrder = component.DisplayOrder,
                DataTypeId = component.DataTypeId
            }).ToList(),
            Rows = rows.Select(MapRow).ToList()
        };
    }

    private static TransactionGridRawRowDto MapRow(TransactionGridRecord record)
    {
        return new TransactionGridRawRowDto
        {
            Values = new Dictionary<string, object?>(record.Values, StringComparer.OrdinalIgnoreCase)
        };
    }
}
