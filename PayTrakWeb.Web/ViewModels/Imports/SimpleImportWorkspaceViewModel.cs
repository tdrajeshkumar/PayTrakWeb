using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Imports;

public sealed class SimpleImportWorkspaceViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public string Subtitle { get; set; } = string.Empty;

    public string ImportType { get; set; } = string.Empty;

    public bool RequiresPayGroup { get; set; }

    public bool RequiresPeriod { get; set; }

    public List<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];
}
