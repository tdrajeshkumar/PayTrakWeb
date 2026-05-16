namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeStatutoryInfoDto
{
    public int PayModeId { get; init; }
    public int BankId { get; init; }
    public string AccountNo { get; init; } = string.Empty;
    public string IfscCode { get; init; } = string.Empty;
    public string PfNo { get; init; } = string.Empty;
    public string UanNo { get; init; } = string.Empty;
    public string EsiNo { get; init; } = string.Empty;
    public string PanNo { get; init; } = string.Empty;
    public string AadhaarNo { get; init; } = string.Empty;
    public int ReimbursementPayModeId { get; init; }
    public int ReimbursementBankId { get; init; }
    public string ReimbursementAcNo { get; init; } = string.Empty;
    public string ReimbursementIfscCode { get; init; } = string.Empty;
    public bool PfApplicable { get; init; }
    public bool EsiApplicable { get; init; }
    public bool PensionApplicable { get; init; }
}
