using PayTrakWeb.Business.Adjustments.Models;

namespace PayTrakWeb.Business.Adjustments.Contracts;

public sealed class ValidateManualAdjustmentResult
{
    public AdjustmentStatus Status { get; set; } = AdjustmentStatus.Draft;

    public bool IsValid { get; set; }

    public IReadOnlyList<string> Errors { get; set; } = [];

    public ManualAdjustmentReviewRow Review { get; set; } = new();
}
