using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class UtilitiesOperationalViewModel
{
    public string Section { get; set; } = "Utilities";

    public string WorkspaceKey { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string ActiveState { get; set; } = "Active";

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public UtilitiesOperationalContextViewModel Context { get; set; } = new();

    public IReadOnlyList<UtilitiesOperationalLinkViewModel> Links { get; set; } = [];
}

public sealed class UtilitiesOperationalContextViewModel
{
    public string ExecutionKey { get; set; } = string.Empty;

    public string Renderer { get; set; } = string.Empty;

    public string DistributionStrategy { get; set; } = string.Empty;

    public string ExportStrategy { get; set; } = string.Empty;

    public string SessionScope { get; set; } = string.Empty;

    public string SelectionMode { get; set; } = "All";

    public int SelectedEmployeeCount { get; set; }

    public string ResolvedWageDateFrom { get; set; } = string.Empty;

    public string ResolvedWageDateTo { get; set; } = string.Empty;
}

public sealed class UtilitiesOperationalLinkViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Href { get; set; } = string.Empty;

    public string Badge { get; set; } = string.Empty;
}
