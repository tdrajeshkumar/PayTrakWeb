using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class CreateManualAdjustmentViewModel
{
    public string WorkspaceKey { get; set; } = "VariableEarnings";

    public string ImportRouteKey { get; set; } = "AdjustmentEarning";

    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public int CompanyId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<string> Errors { get; set; } = [];
}
