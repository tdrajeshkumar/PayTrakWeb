namespace PayTrakWeb.Business.Imports.AdjustmentImports.Models;

public sealed class AdjustmentImportStageRow
{
    public long StageRowId { get; set; }

    public Guid SessionId { get; set; }

    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int? EmployeeId { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public int? ComponentId { get; set; }

    public decimal? Amount { get; set; }

    public string? Remarks { get; set; }

    public bool IsValid { get; set; }

    public string? ValidationErrors { get; set; }

    public DateTime CreatedOn { get; set; }
}
