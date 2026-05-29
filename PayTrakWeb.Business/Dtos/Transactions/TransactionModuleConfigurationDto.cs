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

    public bool SupportsInlineEditing { get; init; }

    public bool SupportsImportWorkflow { get; init; }

    public bool SupportsDirectPersistence { get; init; }

    public bool SupportsDraftWorkflow { get; init; }

    public bool SupportsApprovalWorkflow { get; init; }

    public bool SupportsRevisionMode { get; init; }

    public bool SupportsStaging { get; init; }

    public string? VariableTableName { get; init; }

    public string PeriodFromLabel { get; init; } = "Wage From";

    public string PeriodToLabel { get; init; } = "Wage To";

    public bool PeriodInputsReadOnly { get; init; } = true;

    public bool PeriodManagedByPayGroup { get; init; } = true;
}
