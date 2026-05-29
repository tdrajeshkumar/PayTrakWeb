namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public sealed class AdjustmentComponentMetadata
{
    public int ComponentId { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public bool IsMandatory { get; set; }

    public bool AllowNegative { get; set; }

    public int DisplayOrder { get; set; }

    public int DecimalPrecision { get; set; }
}
