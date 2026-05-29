using PayTrakWeb.Web.ViewModels.Transactions;
using PayTrakWeb.Business.Reconciliation.Models;

namespace PayTrakWeb.Web.ViewModels.Reconciliation;

public sealed class ReconciliationWorkspaceViewModel
{
    public string WorkspaceKey { get; set; } = "gross-variance";

    public string Title { get; set; } = "Gross Variance Reconciliation";

    public string Section { get; set; } = "Reconciliation";

    public ReconciliationWorkspaceCapabilities Capabilities { get; set; } = new();

    public ReconciliationFilterViewModel Filter { get; set; } = new();

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<ReconciliationVarianceRowViewModel> Rows { get; set; } = [];

    public ReconciliationDiagnosticsViewModel Diagnostics { get; set; } = new();

    public int TotalRows { get; set; }

    public int TotalPages { get; set; }

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}
