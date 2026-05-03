namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeDto
{
    public int Id { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Department { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
}
