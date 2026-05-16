namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeSaveRequestDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string ClientCode { get; set; } = string.Empty;
    public int ActiveStatusId { get; set; }
    public int TitleId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? Dob { get; set; }
    public DateTime? Doj { get; set; }
    public DateTime? JoiningAppliedFrom { get; set; }
    public DateTime? Dor { get; set; }
    public DateTime? Dol { get; set; }
    public bool DolStatus { get; set; }
    public bool DorStatus { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int PayModeId { get; set; }
    public int BankId { get; set; }
    public string AccountNo { get; set; } = string.Empty;
    public string IfscCode { get; set; } = string.Empty;
    public string PfNo { get; set; } = string.Empty;
    public string UanNo { get; set; } = string.Empty;
    public string EsiNo { get; set; } = string.Empty;
    public string PanNo { get; set; } = string.Empty;
    public string AadhaarNo { get; set; } = string.Empty;
    public int ReimbursementPayModeId { get; set; }
    public int ReimbursementBankId { get; set; }
    public string ReimbursementAcNo { get; set; } = string.Empty;
    public string ReimbursementIfscCode { get; set; } = string.Empty;
    public DateTime? IncEffectiveFrom { get; set; }
    public DateTime? IncAppliedFrom { get; set; }
    public string FatherName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int MaritalStatusId { get; set; }
    public int? NoOfChildren { get; set; }
    public int ProcessStatusId { get; set; }
    public int PayGroupId { get; set; }
    public int LeaveGroupId { get; set; }
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }
    public int LevelGroupId { get; set; }
    public int GradeId { get; set; }
    public int CategoryId { get; set; }
    public int DivisionId { get; set; }
    public int CostCenterId { get; set; }
    public int StateId { get; set; }
    public int LocationId { get; set; }
    public int PtLocationId { get; set; }
    public int TdsLocationId { get; set; }
    public string CompanyAddress1 { get; set; } = string.Empty;
    public string CompanyAddress2 { get; set; } = string.Empty;
    public string CompanyCity { get; set; } = string.Empty;
    public string CompanyState { get; set; } = string.Empty;
    public string PreCompanyPfNo { get; set; } = string.Empty;
    public string PreCompanyUanNo { get; set; } = string.Empty;
    public bool NewJoineePensionEligibility { get; set; }
    public bool PfApplicable { get; set; }
    public bool EsiApplicable { get; set; }
    public bool PensionApplicable { get; set; }
    public string Col1 { get; set; } = string.Empty;
    public string Col2 { get; set; } = string.Empty;
    public string Col3 { get; set; } = string.Empty;
    public string Col4 { get; set; } = string.Empty;
    public string Col5 { get; set; } = string.Empty;
    public string Col6 { get; set; } = string.Empty;
    public string Col7 { get; set; } = string.Empty;
    public string Col8 { get; set; } = string.Empty;
    public string Col9 { get; set; } = string.Empty;
    public string Col10 { get; set; } = string.Empty;
}
