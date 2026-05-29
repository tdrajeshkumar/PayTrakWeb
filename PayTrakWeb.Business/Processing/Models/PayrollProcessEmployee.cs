namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollProcessEmployee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
