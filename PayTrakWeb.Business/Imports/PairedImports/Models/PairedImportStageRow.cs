namespace PayTrakWeb.Business.Imports.PairedImports.Models;

public sealed class PairedImportStageRow
{
    public Guid SessionId { get; set; }

    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ValidationStatus { get; set; } = string.Empty;

    public string ValidationMessage { get; set; } = string.Empty;

    public bool IsDuplicate { get; set; }

    public Dictionary<string, string> Fields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
