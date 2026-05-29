namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class AdjustmentEmployeeHistoryViewModel
{
    public string WorkspaceKey { get; set; } = "VariableEarnings";

    public string Title { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public IReadOnlyList<AdjustmentEmployeeHistoryRowViewModel> Rows { get; set; } = [];

    public int TotalRows { get; set; }

    public int TotalPages { get; set; }

    public AdjustmentEmployeeHistoryFilterViewModel Filter { get; set; } = new();

    public string? ErrorMessage { get; set; }
}
