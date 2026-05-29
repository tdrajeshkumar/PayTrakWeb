using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Reports;

public sealed class ReportsDocumentWorkspaceViewModel
{
    public string Section { get; set; } = "Reports";

    public string NavigationSection { get; set; } = "Reports";

    public string WorkspaceKey { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string SelectionMode { get; set; } = "All";

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public ReportsDocumentContextViewModel Context { get; set; } = new();

    public IReadOnlyList<ReportsDocumentLinkViewModel> WorkspaceLinks { get; set; } = [];

    public IReadOnlyList<ReportsDocumentActionViewModel> Actions { get; set; } = [];
}

public sealed class ReportsDocumentContextViewModel
{
    public string ExecutionKey { get; set; } = string.Empty;

    public string Renderer { get; set; } = string.Empty;

    public string DistributionStrategy { get; set; } = string.Empty;

    public string ExportStrategy { get; set; } = string.Empty;

    public string SessionScope { get; set; } = string.Empty;

    public string ResolvedWageDateFrom { get; set; } = string.Empty;

    public string ResolvedWageDateTo { get; set; } = string.Empty;

    public string SelectionMode { get; set; } = string.Empty;
}

public sealed class ReportsDocumentLinkViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Href { get; set; } = string.Empty;

    public string Badge { get; set; } = string.Empty;
}

public sealed class ReportsDocumentActionViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Href { get; set; } = string.Empty;

    public string Tone { get; set; } = "outline-primary";
}
