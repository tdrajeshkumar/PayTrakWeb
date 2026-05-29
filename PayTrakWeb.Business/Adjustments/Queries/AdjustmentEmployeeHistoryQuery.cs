using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Business.Adjustments.Queries;

public sealed class AdjustmentEmployeeHistoryQuery
{
    public AdjustmentWorkspaceType WorkspaceType { get; set; } = AdjustmentWorkspaceType.Earnings;

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 25;
}
