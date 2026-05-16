namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeOfficialInfoDto
{
    public int PayGroupId { get; init; }
    public int LeaveGroupId { get; init; }
    public int DepartmentId { get; init; }
    public int DesignationId { get; init; }
    public int LevelGroupId { get; init; }
    public int GradeId { get; init; }
    public int CategoryId { get; init; }
    public int DivisionId { get; init; }
    public int CostCenterId { get; init; }
    public int StateId { get; init; }
    public int LocationId { get; init; }
    public int PtLocationId { get; init; }
    public int TdsLocationId { get; init; }
    public string CompanyAddress1 { get; init; } = string.Empty;
    public string CompanyAddress2 { get; init; } = string.Empty;
    public string CompanyCity { get; init; } = string.Empty;
    public string CompanyState { get; init; } = string.Empty;
    public string PreCompanyPfNo { get; init; } = string.Empty;
    public string PreCompanyUanNo { get; init; } = string.Empty;
    public bool NewJoineePensionEligibility { get; init; }
    public DateTime? IncEffectiveFrom { get; init; }
    public DateTime? IncAppliedFrom { get; init; }
}
