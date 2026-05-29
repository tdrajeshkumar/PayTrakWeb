using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class AdjustmentLedgerFilterViewModel
{
    public string WorkspaceKey { get; set; } = "VariableEarnings";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ComponentCode { get; set; }

    public AdjustmentSourceType? SourceType { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}
