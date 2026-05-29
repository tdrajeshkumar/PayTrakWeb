namespace PayTrakWeb.Web.ViewModels.Imports.AdjustmentImports;

public sealed class AdjustmentImportReviewPageViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public required AdjustmentImportSessionViewModel Session { get; set; }

    public required AdjustmentImportReviewFilterViewModel Filters { get; set; }

    public List<AdjustmentImportReviewRowViewModel> Rows { get; set; } = [];

    public int TotalRows { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }

    public int InvalidRowsOnPage { get; set; }

    public int ConflictRowsOnPage { get; set; }
}
