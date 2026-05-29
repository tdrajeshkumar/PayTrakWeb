using PayTrakWeb.Web.ViewModels.Transactions.Grid;

namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionWorkspaceViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = "Transactions";

    public bool IsImportMode { get; set; }

    public TransactionModuleConfigurationViewModel Configuration { get; set; } = new();

    public TransactionFilterViewModel Filter { get; set; } = new();

    public List<TransactionEmployeeViewModel> Employees { get; set; } = [];

    public int TotalRecords { get; set; }

    public int SelectedRecords { get; set; }

    public bool HasDirtyRows { get; set; }

    public int DirtyRowCount { get; set; }

    public string GridStateSnapshotJson { get; set; } = "{}";

    public string WorkflowMode { get; set; } = string.Empty;

    public bool SupportsInlineEditing { get; set; }

    public bool SupportsImportWorkflow { get; set; }

    public bool SupportsDirectPersistence { get; set; }

    public List<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public TransactionGridViewModel Grid { get; set; } = new();
}
