namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeLookupDto
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}
