namespace PayTrakWeb.Business.Imports.Models;

public sealed class WorkbookMetadata
{
    public string FileName { get; set; } = string.Empty;

    public string SourcePath { get; set; } = string.Empty;

    public IReadOnlyList<WorkbookSheetMetadata> Sheets { get; set; } = [];
}
