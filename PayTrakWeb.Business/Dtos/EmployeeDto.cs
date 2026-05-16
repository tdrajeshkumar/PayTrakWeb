namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeDto
{
    public int Id { get; init; }
    public string EmployeeCode { get; init; } = string.Empty;
    public string ClientCode { get; init; } = string.Empty;
    public EmployeePersonalInfoDto Personal { get; init; } = new();
    public EmployeeOfficialInfoDto Official { get; init; } = new();
    public EmployeeStatutoryInfoDto Statutory { get; init; } = new();
    public EmployeeCommonInfoDto Common { get; init; } = new();
}
