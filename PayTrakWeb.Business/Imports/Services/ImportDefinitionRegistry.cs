using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services;

public class ImportDefinitionRegistry : IImportDefinitionRegistry
{
    private readonly IReadOnlyDictionary<string, ImportDefinition> _definitions;

    public ImportDefinitionRegistry()
    {
        _definitions = new Dictionary<string, ImportDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            [ImportTypes.MasterImport] = new()
            {
                ImportType = ImportTypes.MasterImport,
                DisplayName = "Master Import",
                DumpTableName = "MasterImportStage",
                JsonSchemaName = "MasterImport.json",
                ValidationProfile = "MasterData.CodeName",
                SupportsRevisionMode = true,
                SupportsEditMode = false,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.MasterImport,
                WorkflowFamily = WorkflowFamily.MasterImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["ShortName", "Name"],
                MinimumColumnCount = 2
            },
            [ImportTypes.FixedSalary] = new()
            {
                ImportType = ImportTypes.FixedSalary,
                DisplayName = "Fixed Salary Import",
                DumpTableName = "FixedSalaryImportDump",
                JsonSchemaName = "EmpFixedSalaryMasterDump.json",
                ValidationProfile = "FixedSalary",
                SchemaBuilder = "Hybrid.Wide.FixedSalary",
                SupportsRevisionMode = false,
                SupportsEditMode = false,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.FixedSalary,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2
            },
            [ImportTypes.SalaryAdjustment] = new()
            {
                ImportType = ImportTypes.SalaryAdjustment,
                DisplayName = "Salary Adjustment Import",
                DumpTableName = "SalaryAdjustmentDump",
                JsonSchemaName = "SalaryAdjustmentDump.json",
                ValidationProfile = "Adjustment.Generic",
                SchemaBuilder = "Hybrid.Long.Adjustment",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.SalaryAdjustment,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmployeeCode", "ComponentCode", "Amount"],
                MinimumColumnCount = 3
            },
            [ImportTypes.AdjustmentEarning] = new()
            {
                ImportType = ImportTypes.AdjustmentEarning,
                DisplayName = "Adjustment Earnings Import",
                DumpTableName = "AdjustmentImportStage",
                JsonSchemaName = "SalaryAdjustmentLongForm.json",
                ValidationProfile = "Adjustment.Earning",
                SchemaBuilder = "Hybrid.Long.Adjustment",
                SupportsRevisionMode = true,
                SupportsEditMode = false,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.SalaryAdjustment,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmployeeCode", "ComponentCode", "Amount"],
                MinimumColumnCount = 3
            },
            [ImportTypes.AdjustmentDeduction] = new()
            {
                ImportType = ImportTypes.AdjustmentDeduction,
                DisplayName = "Adjustment Deductions Import",
                DumpTableName = "AdjustmentImportStage",
                JsonSchemaName = "SalaryAdjustmentLongForm.json",
                ValidationProfile = "Adjustment.Deduction",
                SchemaBuilder = "Hybrid.Long.Adjustment",
                SupportsRevisionMode = true,
                SupportsEditMode = false,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.SalaryAdjustment,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmployeeCode", "ComponentCode", "Amount"],
                MinimumColumnCount = 3
            },
            [ImportTypes.AdjustmentOthers] = new()
            {
                ImportType = ImportTypes.AdjustmentOthers,
                DisplayName = "Adjustment Others Import",
                DumpTableName = "AdjustmentImportStage",
                JsonSchemaName = "SalaryAdjustmentLongForm.json",
                ValidationProfile = "Adjustment.Other",
                SchemaBuilder = "Hybrid.Long.Adjustment",
                SupportsRevisionMode = true,
                SupportsEditMode = false,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.SalaryAdjustment,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmployeeCode", "ComponentCode", "Amount"],
                MinimumColumnCount = 3
            },
            [ImportTypes.VariableEarning] = new()
            {
                ImportType = ImportTypes.VariableEarning,
                DisplayName = "Variable Salary - Earning Import",
                DumpTableName = "VariableEarningDump",
                JsonSchemaName = "VariableEarningDump.json",
                ValidationProfile = "VariableSalary.Earning",
                SchemaBuilder = "Hybrid.Wide.VariableSalary",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.VariableEarning,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2
            },
            [ImportTypes.VariableDeduction] = new()
            {
                ImportType = ImportTypes.VariableDeduction,
                DisplayName = "Variable Salary - Deduction Import",
                DumpTableName = "VariableDeductionDump",
                JsonSchemaName = "VariableDeductionDump.json",
                ValidationProfile = "VariableSalary.Deduction",
                SchemaBuilder = "Hybrid.Wide.VariableSalary",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.VariableDeduction,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2
            },
            [ImportTypes.VariableOthers] = new()
            {
                ImportType = ImportTypes.VariableOthers,
                DisplayName = "Variable Salary - Others Import",
                DumpTableName = "VariableOthersDump",
                JsonSchemaName = "VariableOthersDump.json",
                ValidationProfile = "VariableSalary.Other",
                SchemaBuilder = "Hybrid.Wide.VariableSalary",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.VariableOthers,
                WorkflowFamily = WorkflowFamily.SalaryImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2
            },
            [ImportTypes.NewJoinee] = new()
            {
                ImportType = ImportTypes.NewJoinee,
                DisplayName = "New Joinee Import",
                DumpTableName = "EmployeeImportStage",
                JsonSchemaName = "EmployeeImportDump.json",
                ValidationProfile = "Employee.NewJoinee",
                SupportsRevisionMode = false,
                SupportsEditMode = false,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.NewJoinee,
                WorkflowFamily = WorkflowFamily.EmployeeImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "Name", "Gender", "DOB", "DOJ", "PayGroupName", "PayModeName"],
                MinimumColumnCount = 7
            },
            [ImportTypes.ExistingEmployee] = new()
            {
                ImportType = ImportTypes.ExistingEmployee,
                DisplayName = "Existing Employee Import",
                DumpTableName = "EmployeeImportStage",
                JsonSchemaName = "EmployeeImportDump.json",
                ValidationProfile = "Employee.Existing",
                SupportsRevisionMode = false,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.ExistingEmployee,
                WorkflowFamily = WorkflowFamily.EmployeeImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2,
                AllowUnexpectedHeaders = false
            },
            [ImportTypes.EmployeeOtherInformation] = new()
            {
                ImportType = ImportTypes.EmployeeOtherInformation,
                DisplayName = "Employee Other Information Import",
                DumpTableName = "EmployeeImportStage",
                JsonSchemaName = "EmployeeImportDump.json",
                ValidationProfile = "Employee.OtherInformation",
                SupportsRevisionMode = false,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.EmployeeOtherInformation,
                WorkflowFamily = WorkflowFamily.EmployeeImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2,
                AllowUnexpectedHeaders = false
            },
            [ImportTypes.TaxDeclaration] = new()
            {
                ImportType = ImportTypes.TaxDeclaration,
                DisplayName = "Tax Declaration Import",
                DumpTableName = "PairedImportStage",
                JsonSchemaName = "TaxDeclProofDump.json",
                ValidationProfile = "Tax.Declaration",
                SupportsRevisionMode = false,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.TaxDeclaration,
                WorkflowFamily = WorkflowFamily.TaxImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "TDSLocation"],
                MinimumColumnCount = 3,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.TaxProof] = new()
            {
                ImportType = ImportTypes.TaxProof,
                DisplayName = "Tax Proof Import",
                DumpTableName = "PairedImportStage",
                JsonSchemaName = "TaxProofDump.json",
                ValidationProfile = "Tax.Proof",
                SupportsRevisionMode = false,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.TaxProof,
                WorkflowFamily = WorkflowFamily.TaxImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "TDSLocation"],
                MinimumColumnCount = 3,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.TaxAdjustment] = new()
            {
                ImportType = ImportTypes.TaxAdjustment,
                DisplayName = "Tax Adjustment Import",
                DumpTableName = "TaxAdjustmentImportStage",
                JsonSchemaName = "TaxAdjustmentDump.json",
                ValidationProfile = "Tax.Adjustment",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.TaxAdjustment,
                WorkflowFamily = WorkflowFamily.TaxImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace,
                RequiredHeaders = ["EmpCode"],
                MinimumColumnCount = 2,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.RentDeclaration] = new()
            {
                ImportType = ImportTypes.RentDeclaration,
                DisplayName = "Rent Declaration Import",
                DumpTableName = "PairedImportStage",
                JsonSchemaName = "RentDeclProofDump.json",
                ValidationProfile = "Tax.RentDeclaration",
                SupportsRevisionMode = false,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.RentDeclaration,
                WorkflowFamily = WorkflowFamily.TaxImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"],
                MinimumColumnCount = 13,
                AllowUnexpectedHeaders = false
            },
            [ImportTypes.RentProof] = new()
            {
                ImportType = ImportTypes.RentProof,
                DisplayName = "Rent Proof Import",
                DumpTableName = "PairedImportStage",
                JsonSchemaName = "RentProofDump.json",
                ValidationProfile = "Tax.RentProof",
                SupportsRevisionMode = false,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.RentProof,
                WorkflowFamily = WorkflowFamily.TaxImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"],
                MinimumColumnCount = 13,
                AllowUnexpectedHeaders = false
            },
            [ImportTypes.LeaveBalance] = new()
            {
                ImportType = ImportTypes.LeaveBalance,
                DisplayName = "Leave Balance Import",
                DumpTableName = "LeaveReimbursementImportStage",
                JsonSchemaName = "LeaveBalanceMasterDump.json",
                ValidationProfile = "Leave.Balance",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.LeaveBalance,
                WorkflowFamily = WorkflowFamily.LeaveImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "LEAVE_TYPE"],
                MinimumColumnCount = 3,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.LeaveEntry] = new()
            {
                ImportType = ImportTypes.LeaveEntry,
                DisplayName = "Leave Entry Import",
                DumpTableName = "LeaveReimbursementImportStage",
                JsonSchemaName = "LeaveEntryDump.json",
                ValidationProfile = "Leave.Entry",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.LeaveEntry,
                WorkflowFamily = WorkflowFamily.LeaveImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "LEAVE_TYPE", "FromDate", "ToDate", "TotalDays"],
                MinimumColumnCount = 5,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.ReimbursementEligibility] = new()
            {
                ImportType = ImportTypes.ReimbursementEligibility,
                DisplayName = "Reimbursement Eligibility Import",
                DumpTableName = "LeaveReimbursementImportStage",
                JsonSchemaName = "ReimbursementEligibilityDump.json",
                ValidationProfile = "Reimbursement.Eligibility",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.ReimbursementEligibility,
                WorkflowFamily = WorkflowFamily.ReimbursementImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "ReimbursementType", "Effective_From", "Annual_Eligibility"],
                MinimumColumnCount = 4,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.ReimbursementClaim] = new()
            {
                ImportType = ImportTypes.ReimbursementClaim,
                DisplayName = "Reimbursement Claim Import",
                DumpTableName = "LeaveReimbursementImportStage",
                JsonSchemaName = "ReimbursementClaimDump.json",
                ValidationProfile = "Reimbursement.Claim",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.ReimbursementClaim,
                WorkflowFamily = WorkflowFamily.ReimbursementImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "ReimbursementType", "BillSubmittedAmount"],
                MinimumColumnCount = 3,
                AllowUnexpectedHeaders = true
            },
            [ImportTypes.PreviousYearBalance] = new()
            {
                ImportType = ImportTypes.PreviousYearBalance,
                DisplayName = "Previous Year Balance Import",
                DumpTableName = "LeaveReimbursementImportStage",
                JsonSchemaName = "ReimbursementPreYrBalDump.json",
                ValidationProfile = "Reimbursement.PreviousYearBalance",
                SupportsRevisionMode = true,
                SupportsEditMode = true,
                RequiresDuplicateValidation = true,
                RequiresMasterValidation = true,
                CommitStrategyName = ImportCommitStrategyNames.PreviousYearBalance,
                WorkflowFamily = WorkflowFamily.ReimbursementImport,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace,
                RequiredHeaders = ["EmpCode", "ReimbursementType", "PrevYearBalance", "FYStartDate", "FYEndDate"],
                MinimumColumnCount = 5,
                AllowUnexpectedHeaders = true
            }
        };
    }

    public ImportDefinition Get(string importType)
    {
        if (!_definitions.TryGetValue(importType, out var definition))
        {
            throw new KeyNotFoundException($"Import definition '{importType}' is not registered.");
        }

        return definition;
    }

    public IReadOnlyList<ImportDefinition> GetAll()
    {
        return _definitions.Values.ToList();
    }
}
