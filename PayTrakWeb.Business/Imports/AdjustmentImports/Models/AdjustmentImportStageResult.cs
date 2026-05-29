namespace PayTrakWeb.Business.Imports.AdjustmentImports.Models;

public sealed class AdjustmentImportStageResult
{
    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }
}
