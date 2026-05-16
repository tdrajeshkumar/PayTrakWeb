namespace PayTrakWeb.Data.Models;

public sealed class EmployeeGridModel
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
}
