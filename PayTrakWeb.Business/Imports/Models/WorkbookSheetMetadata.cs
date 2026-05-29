namespace PayTrakWeb.Business.Imports.Models;

public sealed class WorkbookSheetMetadata
{
    public string SheetName { get; set; } = string.Empty;

    public IReadOnlyList<string> Headers { get; set; } = [];

    public int RowCount { get; set; }

    public IReadOnlyList<IReadOnlyDictionary<string, string>> PreviewRows { get; set; } = [];
}
