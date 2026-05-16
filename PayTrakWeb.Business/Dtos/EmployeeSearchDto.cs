namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeSearchDto
{
    public int Id { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public string DisplayText => $"{EmployeeCode} - {EmployeeName}".Trim();
}
