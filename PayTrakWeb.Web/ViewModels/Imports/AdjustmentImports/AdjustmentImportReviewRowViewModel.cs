namespace PayTrakWeb.Web.ViewModels.Imports.AdjustmentImports;

public sealed class AdjustmentImportReviewRowViewModel
{
    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string? EmployeeName { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public decimal? Amount { get; set; }

    public bool IsValid { get; set; }

    public string? ValidationErrors { get; set; }

    public bool HasConflict { get; set; }

    public string? ConflictReason { get; set; }
}
