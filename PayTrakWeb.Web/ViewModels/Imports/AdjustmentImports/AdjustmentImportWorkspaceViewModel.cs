using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Imports.AdjustmentImports;

public sealed class AdjustmentImportWorkspaceViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public List<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public string DefaultImportType { get; set; } = string.Empty;
}
