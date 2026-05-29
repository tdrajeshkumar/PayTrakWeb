namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class AdjustmentEmployeeHistoryRowViewModel
{
    public long AdjustmentId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string SourceType { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
