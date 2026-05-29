namespace PayTrakWeb.Data.Models.Imports;

public sealed class ExistingAdjustmentRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
