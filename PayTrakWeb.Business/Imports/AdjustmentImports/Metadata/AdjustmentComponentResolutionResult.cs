namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public sealed class AdjustmentComponentResolutionResult
{
    public bool IsResolved { get; set; }

    public bool IsEligible { get; set; }

    public string? FailureReason { get; set; }

    public AdjustmentComponentMetadata? Component { get; set; }
}
