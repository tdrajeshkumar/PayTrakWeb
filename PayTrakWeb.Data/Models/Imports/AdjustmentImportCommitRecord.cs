namespace PayTrakWeb.Data.Models.Imports;

public sealed class AdjustmentImportCommitRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentDescription { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string CreatedBy { get; set; } = string.Empty;
}
