namespace PayTrakWeb.Web.ViewModels.Imports.MasterImports;

public sealed class MasterImportSummaryViewModel
{
    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int ErrorRows { get; set; }

    public int SkippedRows { get; set; }

    public int InsertedRows { get; set; }

    public string Duration { get; set; } = string.Empty;
}
