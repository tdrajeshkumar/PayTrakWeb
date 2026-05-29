using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Components;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class SalaryDetailsRetrievalStrategy : ITransactionRetrievalStrategy
{
    private readonly ITransactionComponentRepository _componentRepository;
    private readonly ITransactionGridRepository _gridRepository;

    public SalaryDetailsRetrievalStrategy(
        ITransactionComponentRepository componentRepository,
        ITransactionGridRepository gridRepository)
    {
        _componentRepository = componentRepository;
        _gridRepository = gridRepository;
    }

    public bool CanHandle(TransactionModuleConfigurationDto configuration)
    {
        return configuration.DataSourceKind == TransactionDataSourceKind.SalaryDetails
            && !string.IsNullOrWhiteSpace(configuration.VariableTableName)
            && configuration.SupportsGridRetrieval;
    }

    public async Task<TransactionRetrievalResultDto> RetrieveAllAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var components = await LoadComponentsAsync(configuration, filter, cancellationToken);
        var rows = await _gridRepository.RetrieveAllAsync(
            configuration.VariableTableName!,
            filter.PayGroupId,
            configuration.ComponentTypeId,
            configuration.CalculationTypeId,
            filter.WageFrom!.Value,
            filter.WageTo!.Value,
            cancellationToken);

        return new TransactionRetrievalResultDto
        {
            ModuleKey = configuration.ModuleType.ToString(),
            PayGroupId = filter.PayGroupId,
            Components = components,
            Rows = rows.Select(MapRow).ToList()
        };
    }

    public async Task<TransactionRetrievalResultDto> RetrieveSelectionAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        var components = await LoadComponentsAsync(configuration, filter, cancellationToken);
        var rows = await _gridRepository.RetrieveSelectionAsync(
            configuration.VariableTableName!,
            filter.PayGroupId,
            configuration.ComponentTypeId,
            filter.WageFrom!.Value,
            filter.WageTo!.Value,
            string.Join(",", employeeCodes),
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
        var components = await _componentRepository.GetComponentsAsync(
            filter.PayGroupId,
            configuration.ComponentTypeId,
            configuration.CalculationTypeId > 0 ? configuration.CalculationTypeId : null,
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

    private static TransactionGridRawRowDto MapRow(PayTrakWeb.Data.Models.Transactions.TransactionGridRecord record)
    {
        return new TransactionGridRawRowDto
        {
            Values = new Dictionary<string, object?>(record.Values, StringComparer.OrdinalIgnoreCase)
        };
    }
}
