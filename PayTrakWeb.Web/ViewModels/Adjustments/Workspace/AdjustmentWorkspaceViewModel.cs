using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class AdjustmentWorkspaceViewModel
{
    public string WorkspaceKey { get; set; } = "VariableEarnings";

    public string ImportRouteKey { get; set; } = "AdjustmentEarning";

    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public AdjustmentLedgerFilterViewModel Filter { get; set; } = new();

    public AdjustmentLedgerSummaryViewModel Summary { get; set; } = new();

    public IReadOnlyList<AdjustmentLedgerRowViewModel> Rows { get; set; } = [];

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public int TotalRows { get; set; }

    public int TotalPages { get; set; }

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}
