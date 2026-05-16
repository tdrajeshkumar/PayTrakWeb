using PayTrakWeb.Web.ViewModels.Transactions.Grid;

namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionWorkspaceViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = "Transactions";

    public TransactionModuleConfigurationViewModel Configuration { get; set; } = new();

    public TransactionFilterViewModel Filter { get; set; } = new();

    public List<TransactionEmployeeViewModel> Employees { get; set; } = [];

    public int TotalRecords { get; set; }

    public int SelectedRecords { get; set; }

    public bool HasDirtyRows { get; set; }

    public int DirtyRowCount { get; set; }

    public string GridStateSnapshotJson { get; set; } = "{}";

    public List<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public TransactionGridViewModel Grid { get; set; } = new();
}
