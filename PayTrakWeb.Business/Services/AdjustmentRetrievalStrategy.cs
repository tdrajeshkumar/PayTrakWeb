using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Components;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Services;

public sealed class AdjustmentRetrievalStrategy : ITransactionRetrievalStrategy
{
    private readonly ITransactionComponentRepository _componentRepository;
    private readonly IAdjustmentRepository _adjustmentRepository;

    public AdjustmentRetrievalStrategy(
        ITransactionComponentRepository componentRepository,
        IAdjustmentRepository adjustmentRepository)
    {
        _componentRepository = componentRepository;
        _adjustmentRepository = adjustmentRepository;
    }

    public bool CanHandle(TransactionModuleConfigurationDto configuration)
    {
        return configuration.DataSourceKind == TransactionDataSourceKind.AdjustmentEntry
            && configuration.SupportsGridRetrieval;
    }

    public Task<TransactionRetrievalResultDto> RetrieveAllAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        return RetrieveAsync(configuration, filter, string.Empty, cancellationToken);
    }

    public Task<TransactionRetrievalResultDto> RetrieveSelectionAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        return RetrieveAsync(configuration, filter, string.Join(",", employeeCodes), cancellationToken);
    }

    private async Task<TransactionRetrievalResultDto> RetrieveAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        string employeeCodes,
        CancellationToken cancellationToken)
    {
        var components = await LoadComponentsAsync(configuration, filter, cancellationToken);
        var rows = await _adjustmentRepository.RetrieveAsync(
            filter.PayGroupId,
            filter.WageFrom!.Value,
            filter.WageTo!.Value,
            configuration.ComponentTypeId,
            employeeCodes,
            cancellationToken);

        return new TransactionRetrievalResultDto
        {
            ModuleKey = configuration.ModuleType.ToString(),
            PayGroupId = filter.PayGroupId,
            Components = components,
            Rows = rows.Select(MapRow).ToList()
        };
    }

    private async Task<List<TransactionComponentDto>> LoadComponentsAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        CancellationToken cancellationToken)
    {
        int? calculationTypeId = configuration.CalculationTypeId > 0
            ? configuration.CalculationTypeId
            : null;

        var components = await _componentRepository.GetComponentsAsync(
            filter.PayGroupId,
            configuration.ComponentTypeId,
            calculationTypeId,
            cancellationToken);

        return components.Select(record => new TransactionComponentDto
        {
            ColumnKey = record.ColumnKey,
            HeaderText = record.HeaderText,
            ComponentCode = record.ComponentCode,
            ComponentTypeId = record.ComponentTypeId,
            DisplayOrder = record.DisplayOrder,
            DataTypeId = record.DataTypeId
        }).ToList();
    }

    private static TransactionGridRawRowDto MapRow(TransactionGridRecord record)
    {
        return new TransactionGridRawRowDto
        {
            Values = new Dictionary<string, object?>(record.Values, StringComparer.OrdinalIgnoreCase)
        };
    }
}
