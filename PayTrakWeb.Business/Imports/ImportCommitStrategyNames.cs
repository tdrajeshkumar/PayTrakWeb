namespace PayTrakWeb.Business.Imports;

public static class ImportCommitStrategyNames
{
    public const string MasterImport = "MasterImportCommitStrategy";
    public const string FixedSalary = "FixedSalaryCommitStrategy";
    public const string SalaryAdjustment = "SalaryAdjustmentCommitStrategy";
    public const string VariableEarning = "VariableEarningCommitStrategy";
    public const string VariableDeduction = "VariableDeductionCommitStrategy";
    public const string VariableOthers = "VariableOthersCommitStrategy";
    public const string NewJoinee = "NewJoineeCommitStrategy";
    public const string ExistingEmployee = "ExistingEmployeePatchStrategy";
    public const string EmployeeOtherInformation = "EmployeeOtherInformationPatchStrategy";
    public const string TaxDeclaration = "TaxDeclarationCommitStrategy";
    public const string TaxProof = "TaxProofCommitStrategy";
    public const string TaxAdjustment = "TaxAdjustmentCommitStrategy";
    public const string RentDeclaration = "RentDeclarationCommitStrategy";
    public const string RentProof = "RentProofCommitStrategy";
    public const string LeaveBalance = "LeaveBalanceCommitStrategy";
    public const string LeaveEntry = "LeaveEntryCommitStrategy";
    public const string ReimbursementEligibility = "ReimbursementEligibilityCommitStrategy";
    public const string ReimbursementClaim = "ReimbursementClaimCommitStrategy";
    public const string PreviousYearBalance = "PreviousYearBalanceCommitStrategy";
}
