namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class AdjustmentEmployeeHistoryFilterViewModel
{
    public string WorkspaceKey { get; set; } = "VariableEarnings";

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 25;
}
