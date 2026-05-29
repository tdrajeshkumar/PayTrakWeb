namespace PayTrakWeb.Business.Imports.AdjustmentImports.Dtos;

public sealed class AdjustmentImportReviewRowDto
{
    public long StageRowId { get; set; }

    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string? EmployeeName { get; set; }

    public int? EmployeeId { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public int? ComponentId { get; set; }

    public decimal? Amount { get; set; }

    public string? Remarks { get; set; }

    public bool IsValid { get; set; }

    public string? ValidationErrors { get; set; }

    public bool HasConflict { get; set; }

    public string? ConflictReason { get; set; }
}
