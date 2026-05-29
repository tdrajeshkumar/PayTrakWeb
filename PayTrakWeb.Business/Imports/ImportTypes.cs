namespace PayTrakWeb.Business.Imports;

public static class ImportTypes
{
    public const string MasterImport = "MasterImport";
    public const string FixedSalary = "FixedSalary";
    public const string SalaryAdjustment = "SalaryAdjustment";
    public const string AdjustmentEarning = "AdjustmentEarning";
    public const string AdjustmentDeduction = "AdjustmentDeduction";
    public const string AdjustmentOthers = "AdjustmentOthers";
    public const string VariableEarning = "VariableEarning";
    public const string VariableDeduction = "VariableDeduction";
    public const string VariableOthers = "VariableOthers";
    public const string NewJoinee = "NewJoinee";
    public const string ExistingEmployee = "ExistingEmployee";
    public const string EmployeeOtherInformation = "EmployeeOtherInformation";
    public const string TaxDeclaration = "TaxDeclaration";
    public const string TaxProof = "TaxProof";
    public const string TaxAdjustment = "TaxAdjustment";
    public const string RentDeclaration = "RentDeclaration";
    public const string RentProof = "RentProof";
    public const string LeaveBalance = "LeaveBalance";
    public const string LeaveEntry = "LeaveEntry";
    public const string ReimbursementEligibility = "ReimbursementEligibility";
    public const string ReimbursementClaim = "ReimbursementClaim";
    public const string PreviousYearBalance = "PreviousYearBalance";

    public static bool IsAdjustmentImportType(string? importType)
    {
        return string.Equals(importType, SalaryAdjustment, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, AdjustmentEarning, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, AdjustmentDeduction, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, AdjustmentOthers, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsEmployeeImportType(string? importType)
    {
        return string.Equals(importType, NewJoinee, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ExistingEmployee, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, EmployeeOtherInformation, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsPairedDeclarationImportType(string? importType)
    {
        return string.Equals(importType, TaxDeclaration, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, TaxProof, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, RentDeclaration, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, RentProof, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsLeaveReimbursementImportType(string? importType)
    {
        return string.Equals(importType, LeaveBalance, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, LeaveEntry, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ReimbursementEligibility, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ReimbursementClaim, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, PreviousYearBalance, StringComparison.OrdinalIgnoreCase);
    }
}
