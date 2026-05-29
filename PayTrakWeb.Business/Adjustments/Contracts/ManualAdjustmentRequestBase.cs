namespace PayTrakWeb.Business.Adjustments.Contracts;

public abstract class ManualAdjustmentRequestBase
{
    public Models.AdjustmentWorkspaceType WorkspaceType { get; set; } = Models.AdjustmentWorkspaceType.Earnings;

    public int CompanyId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string UserName { get; set; } = string.Empty;
}
