namespace PayTrakWeb.Business.Imports.Models;

public class ImportValidationResult
{
    public bool IsValid { get; set; }

    public List<string> Errors { get; set; } = new();

    public List<ImportValidationIssue> Issues { get; set; } = new();

    public int InvalidRowCount { get; set; }

    public int ValidRowCount { get; set; }

    public int DuplicateRowCount { get; set; }
}
