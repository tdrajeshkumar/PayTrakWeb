namespace PayTrakWeb.Business.Imports.EmployeeImports.Services;

internal static class EmployeeImportFieldSets
{
    public static readonly HashSet<string> SupportedHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "EmpCode", "ClientCode", "Title", "Name", "MiddleName", "LastName", "Gender", "DOB", "DOJ", "JoiningAppliedFrom",
        "DOL", "DOR", "PayGroupName", "LeaveGroupName", "DepartmentName", "CostCentreName", "GradeName", "DivisionName",
        "DesignationName", "CategoryName", "LocationName", "PTLocationName", "TDSLocationName", "State", "PayModeName",
        "Bank", "ACNo", "IFSCCode", "PFNo", "UANNo", "AadhaarNo", "ESINo", "FatherName", "CompanyAddress1", "CompanyAddress2",
        "CompanyCity", "CompanyState", "OfficialEmailId", "MaritalStatus", "NoOfChildren", "ReimbursementPayMode",
        "ReimbursementBank", "ReimbursementAcNo", "PreCompanyPFNo", "PreCompanyUANNo", "NewJoineePensionEligibility",
        "ProcessStatus", "Active", "EffectiveFrom", "AppliedFrom", "Col1", "Col2", "Col3", "Col4", "Col5", "Col6", "Col7",
        "Col8", "Col9", "Col10", "PANNo", "ReimbursementIFSCCode", "DOLStatus", "DORStatus", "LevelGroupName",
        "IsPFApplicable", "IsESIApplicable", "IsPensionApplicable"
    };

    public static readonly HashSet<string> ExistingEmployeePatchHeaders = new(
        SupportedHeaders.Where(header => !string.Equals(header, "EmpCode", StringComparison.OrdinalIgnoreCase)),
        StringComparer.OrdinalIgnoreCase);

    public static readonly HashSet<string> OtherInformationPatchHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "FatherName", "CompanyAddress1", "CompanyAddress2", "CompanyCity", "CompanyState", "OfficialEmailId", "MaritalStatus",
        "NoOfChildren", "Col1", "Col2", "Col3", "Col4", "Col5", "Col6", "Col7", "Col8", "Col9", "Col10"
    };
}
