namespace PayTrakWeb.Data.Models.Adjustments;

public sealed class ManualAdjustmentCommitRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentDescription { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
