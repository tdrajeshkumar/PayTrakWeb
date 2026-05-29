using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Business.Adjustments.Queries;

public sealed class AdjustmentLedgerQuery
{
    public AdjustmentWorkspaceType WorkspaceType { get; set; } = AdjustmentWorkspaceType.Earnings;

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ComponentCode { get; set; }

    public AdjustmentSourceType? SourceType { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}
