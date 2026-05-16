namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeGridDto
{
    public int Id { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public string DepartmentName { get; init; } = string.Empty;
    public string StatusName { get; init; } = string.Empty;
}
