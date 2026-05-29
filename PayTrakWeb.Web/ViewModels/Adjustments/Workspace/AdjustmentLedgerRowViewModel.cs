namespace PayTrakWeb.Web.ViewModels.Adjustments.Workspace;

public sealed class AdjustmentLedgerRowViewModel
{
    public long AdjustmentId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string SourceType { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }

    public bool HasConflict { get; set; }

    public string? ConflictReason { get; set; }
}
