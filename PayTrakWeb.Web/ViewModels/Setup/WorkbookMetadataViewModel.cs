namespace PayTrakWeb.Web.ViewModels.Setup;

public sealed class WorkbookMetadataViewModel
{
    public string FileName { get; set; } = string.Empty;

    public string SourcePath { get; set; } = string.Empty;

    public List<WorkbookSheetViewModel> Sheets { get; set; } = [];
}

public sealed class WorkbookSheetViewModel
{
    public string SheetName { get; set; } = string.Empty;

    public List<string> Headers { get; set; } = [];

    public int RowCount { get; set; }

    public List<Dictionary<string, string>> PreviewRows { get; set; } = [];
}
