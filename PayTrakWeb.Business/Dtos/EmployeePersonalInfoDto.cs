namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeePersonalInfoDto
{
    public int ActiveStatusId { get; init; }
    public int TitleId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string MiddleName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public DateTime? Dob { get; init; }
    public DateTime? Doj { get; init; }
    public DateTime? JoiningAppliedFrom { get; init; }
    public DateTime? Dol { get; init; }
    public DateTime? Dor { get; init; }
    public bool DolStatus { get; init; }
    public bool DorStatus { get; init; }
    public int MaritalStatusId { get; init; }
    public int? NoOfChildren { get; init; }
    public int ProcessStatusId { get; init; }
    public string FatherName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}
