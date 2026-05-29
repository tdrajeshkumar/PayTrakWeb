namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionModuleConfigurationViewModel
{
    public int ModuleType { get; set; }

    public string Title { get; set; } = string.Empty;

    public int ComponentTypeId { get; set; }

    public int CalculationTypeId { get; set; }

    public int DataSourceKind { get; set; }

    public bool SupportsEmployeeSelection { get; set; }

    public bool SupportsSaveSelection { get; set; }

    public bool SupportsLoadSelection { get; set; }

    public bool SupportsGridRetrieval { get; set; }

    public bool SupportsGridSave { get; set; }

    public bool SupportsInlineEditing { get; set; }

    public bool SupportsImportWorkflow { get; set; }

    public bool SupportsDirectPersistence { get; set; }

    public bool SupportsDraftWorkflow { get; set; }

    public bool SupportsApprovalWorkflow { get; set; }

    public bool SupportsRevisionMode { get; set; }

    public bool SupportsStaging { get; set; }

    public string? VariableTableName { get; set; }

    public string PeriodFromLabel { get; set; } = "Wage From";

    public string PeriodToLabel { get; set; } = "Wage To";

    public bool PeriodInputsReadOnly { get; set; } = true;

    public bool PeriodManagedByPayGroup { get; set; } = true;
}
