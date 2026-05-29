namespace PayTrakWeb.Web.ViewModels.Imports;

public sealed class DynamicImportReviewPageViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public string CommitUrl { get; set; } = string.Empty;

    public List<string> FieldColumns { get; set; } = [];

    public List<DynamicImportReviewRowViewModel> Rows { get; set; } = [];

    public int TotalRows => Rows.Count;

    public int InvalidRows => Rows.Count(row => !string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase));
}
