using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Business.Adjustments.Contracts;

public sealed class CommitManualAdjustmentResult
{
    public AdjustmentStatus Status { get; set; } = AdjustmentStatus.Draft;

    public bool Success { get; set; }

    public IReadOnlyList<string> Errors { get; set; } = [];

    public int CommittedRows { get; set; }

    public ManualAdjustmentReviewRow Review { get; set; } = new();
}
