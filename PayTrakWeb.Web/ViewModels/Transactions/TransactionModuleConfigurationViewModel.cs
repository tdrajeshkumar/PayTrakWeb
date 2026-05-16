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

    public string? VariableTableName { get; set; }
}
