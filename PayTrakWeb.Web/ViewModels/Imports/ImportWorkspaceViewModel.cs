using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Imports;

public sealed class ImportWorkspaceViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public List<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public ImportSessionDto? Session { get; set; }
}
