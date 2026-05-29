namespace PayTrakWeb.Data.Models.Imports;

public sealed class EmployeeReferenceRecord
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}
