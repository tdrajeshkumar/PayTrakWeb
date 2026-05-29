namespace PayTrakWeb.Data.Models;

public sealed class EmployeeLookupRecord
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}
