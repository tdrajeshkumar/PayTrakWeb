namespace PayTrakWeb.Web.ViewModels.Imports.AdjustmentImports;

public sealed class AdjustmentImportReviewFilterViewModel
{
    public bool? IsValid { get; set; }

    public bool? ConflictRowsOnly { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ComponentCode { get; set; }

    public string? ValidationErrorContains { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 100;

    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }
}
