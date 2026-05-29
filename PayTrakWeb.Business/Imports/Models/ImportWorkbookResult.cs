namespace PayTrakWeb.Business.Imports.Models;

public class ImportWorkbookResult
{
    public string WorksheetName { get; set; } = string.Empty;

    public List<string> Headers { get; set; } = [];

    public List<Dictionary<string, object?>> Rows { get; set; } = [];
}
