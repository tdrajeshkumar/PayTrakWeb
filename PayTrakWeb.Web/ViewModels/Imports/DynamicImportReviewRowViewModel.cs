namespace PayTrakWeb.Web.ViewModels.Imports;

public sealed class DynamicImportReviewRowViewModel
{
    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ValidationStatus { get; set; } = string.Empty;

    public string ValidationMessage { get; set; } = string.Empty;

    public bool IsDuplicate { get; set; }

    public Dictionary<string, string> Fields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
