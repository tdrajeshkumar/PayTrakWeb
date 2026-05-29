using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Business.Adjustments.Contracts;

public sealed class ManualAdjustmentReviewRow
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public AdjustmentSourceType SourceType { get; set; } = AdjustmentSourceType.Manual;

    public bool HasConflict { get; set; }

    public string? ConflictReason { get; set; }
}
