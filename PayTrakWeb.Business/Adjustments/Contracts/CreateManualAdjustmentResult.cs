using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Business.Adjustments.Contracts;

public sealed class CreateManualAdjustmentResult
{
    public AdjustmentStatus Status { get; set; } = AdjustmentStatus.Draft;

    public ManualAdjustmentReviewRow Draft { get; set; } = new();
}
