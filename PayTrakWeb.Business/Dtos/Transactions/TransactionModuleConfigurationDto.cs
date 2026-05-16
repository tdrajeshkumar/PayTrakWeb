namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionModuleConfigurationDto
{
    public TransactionModuleType ModuleType { get; init; }

    public string Title { get; init; } = string.Empty;

    public int ComponentTypeId { get; init; }

    public int CalculationTypeId { get; init; }

    public TransactionDataSourceKind DataSourceKind { get; init; }

    public bool SupportsEmployeeSelection { get; init; }

    public bool SupportsSaveSelection { get; init; }

    public bool SupportsLoadSelection { get; init; }

    public bool SupportsGridRetrieval { get; init; }

    public bool SupportsGridSave { get; init; }

    public string? VariableTableName { get; init; }
}
