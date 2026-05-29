using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;
using System.IO;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportWorkflowRegistryService : IImportWorkflowRegistryService
{
    private static readonly IReadOnlyList<ImportWorkflowTargetDefinition> TargetDefinitions =
    [
        CreateTarget("BankMasterImport", "Bank", "MasterData.CodeName", "MasterImport.Bank"),
        CreateTarget("CategoryMasterImport", "Category", "MasterData.CodeName", "MasterImport.Category"),
        CreateTarget("CostCentreMasterImport", "Cost Centre", "MasterData.CodeName", "MasterImport.CostCentre"),
        CreateTarget("DepartmentMasterImport", "Department", "MasterData.CodeName", "MasterImport.Department"),
        CreateTarget("DesignationMasterImport", "Designation", "MasterData.CodeName", "MasterImport.Designation"),
        CreateTarget("DivisionMasterImport", "Division", "MasterData.CodeName", "MasterImport.Division"),
        CreateTarget("GradeMasterImport", "Grade", "MasterData.CodeName", "MasterImport.Grade"),
        CreateTarget("LevelMasterImport", "Level", "MasterData.CodeName", "MasterImport.Level"),
        CreateTarget("LocationMasterImport", "Location", "MasterData.CodeName", "MasterImport.Location"),
        CreateTarget("PayModeMasterImport", "Pay Mode", "MasterData.CodeName", "MasterImport.PayMode"),
        CreateTarget("ProcessStatusMasterImport", "Status", "MasterData.CodeName", "MasterImport.ProcessStatus"),
        CreateTarget("TdsLocationMasterImport", "TDS Location", "MasterData.CodeName", "MasterImport.TdsLocation"),
        CreateTarget("FixedSalaryImport", "Fixed Salary Import", "FixedSalary", "FixedSalary"),
        CreateTarget("VariableSalaryEarning", "Variable Salary Earning", "VariableSalary.Earning", "VariableSalary.Earning"),
        CreateTarget("VariableSalaryDeduction", "Variable Salary Deduction", "VariableSalary.Deduction", "VariableSalary.Deduction"),
        CreateTarget("VariableSalaryOthers", "Variable Salary Others", "VariableSalary.Other", "VariableSalary.Other"),
        CreateTarget("SalaryAdjustment", "Salary Adjustment", "Adjustment.Generic", "Adjustment.Generic"),
        CreateTarget("TaxDeclaration", "Tax Declaration", "Tax.Declaration", "Tax.Declaration"),
        CreateTarget("TaxAdjustment", "Tax Adjustment", "Tax.Adjustment", "Tax.Adjustment"),
        CreateTarget("RentDeclaration", "Rent Declaration", "Tax.RentDeclaration", "Tax.RentDeclaration"),
        CreateTarget("RentProof", "Rent Proof", "Tax.RentProof", "Tax.RentProof"),
        CreateTarget("LandLordProof", "Land Lord Proof", "Tax.LandLordProof", "Tax.LandLordProof"),
        CreateTarget("BankLoanProof", "Bank Loan Proof", "Tax.BankLoanProof", "Tax.BankLoanProof"),
        CreateTarget("LicDetails", "LIC Details", "Statutory.Lic", "Statutory.Lic"),
        CreateTarget("LeaveBalance", "Leave Balance", "Leave.Balance", "Leave.Balance"),
        CreateTarget("LeaveEntry", "Leave Entry", "Leave.Entry", "Leave.Entry"),
        CreateTarget("LossOfPay", "Loss Of Pay", "Leave.Lop", "Leave.Lop"),
        CreateTarget("LossOfDeletion", "LOP Deletion", "Leave.LopDeletion", "Leave.LopDeletion"),
        CreateTarget("LossOfPayRepay", "LOP Repay", "Leave.LopRepay", "Leave.LopRepay"),
        CreateTarget("ReimbursementEligibility", "Reimbursement Eligibility", "Reimbursement.Eligibility", "Reimbursement.Eligibility"),
        CreateTarget("ReimbursementClaim", "Reimbursement Claim", "Reimbursement.Claim", "Reimbursement.Claim"),
        CreateTarget("PreviousYearBalance", "Previous Year Balance", "Leave.PreviousYearBalance", "Leave.PreviousYearBalance"),
        CreateTarget("NewJoinee", "New Joinee", "Employee.NewJoinee", "Employee.NewJoinee"),
        CreateTarget("ExistingEmployee", "Existing Employee", "Employee.Existing", "Employee.Existing"),
        CreateTarget("EmployeeOtherInformation", "Employee Other Information", "Employee.OtherInformation", "Employee.OtherInformation")
    ];

    private static readonly IReadOnlyDictionary<string, string> SheetAliases =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["BANK"] = "BankMasterImport",
            ["CATAGORY"] = "CategoryMasterImport",
            ["CATEGORY"] = "CategoryMasterImport",
            ["COST CENTRE"] = "CostCentreMasterImport",
            ["DEPARTMENT"] = "DepartmentMasterImport",
            ["DESIGNATION"] = "DesignationMasterImport",
            ["DIVISION"] = "DivisionMasterImport",
            ["GRADE"] = "GradeMasterImport",
            ["LEVEL"] = "LevelMasterImport",
            ["LOCATION"] = "LocationMasterImport",
            ["PAYMODE"] = "PayModeMasterImport",
            ["STATUS"] = "ProcessStatusMasterImport",
            ["TDS LOCATION"] = "TdsLocationMasterImport",
            ["FIXED SALARY MASTER"] = "FixedSalaryImport",
            ["VARIABLE EARNING"] = "VariableSalaryEarning",
            ["VARIABLE DEDUCTION"] = "VariableSalaryDeduction",
            ["VARIABLE OTHERS"] = "VariableSalaryOthers",
            ["SalaryAdjustment"] = "SalaryAdjustment",
            ["TAX DECLARATION"] = "TaxDeclaration",
            ["TAX ADJUSTMENTS"] = "TaxAdjustment",
            ["RENT DECLARATION"] = "RentDeclaration",
            ["RENT PROOF"] = "RentProof",
            ["LAND LORD PROOF"] = "LandLordProof",
            ["BANK LOAN PROOF"] = "BankLoanProof",
            ["LIC DETAILS"] = "LicDetails",
            ["LEAVE BALANCE"] = "LeaveBalance",
            ["LEAVE ENTRY"] = "LeaveEntry",
            ["LOP"] = "LossOfPay",
            ["LOP DELETION"] = "LossOfDeletion",
            ["LOP REPAY"] = "LossOfPayRepay",
            ["REIMBURSEMENT ELI"] = "ReimbursementEligibility",
            ["REIMBURSEMENT CLAIM"] = "ReimbursementClaim",
            ["REM PREV YEAR BALANCE"] = "PreviousYearBalance",
            ["NEW JOINEE"] = "NewJoinee",
            ["EXISTING EMPLOYEE"] = "ExistingEmployee",
            ["EMPLOYEE OTHER INFORMATION"] = "EmployeeOtherInformation",
            ["FATHER"] = "EmployeeOtherInformation"
        };

    private readonly IWorkbookMetadataReader _metadataReader;
    private readonly IImportWorkflowDefinitionRepository _repository;

    public ImportWorkflowRegistryService(
        IWorkbookMetadataReader metadataReader,
        IImportWorkflowDefinitionRepository repository)
    {
        _metadataReader = metadataReader;
        _repository = repository;
    }

    public async Task<ImportWorkflowRegistryWorkspace> GetWorkspaceAsync(CancellationToken cancellationToken = default)
    {
        var savedDefinitions = await LoadSavedDefinitionsAsync(cancellationToken).ConfigureAwait(false);
        var lastWorkbookPath = await _repository.GetLastWorkbookPathAsync(cancellationToken).ConfigureAwait(false) ?? string.Empty;
        WorkbookMetadata? workbook = null;

        if (!string.IsNullOrWhiteSpace(lastWorkbookPath) && File.Exists(lastWorkbookPath))
        {
            try
            {
                await using var stream = File.OpenRead(lastWorkbookPath);
                workbook = await _metadataReader
                    .ReadAsync(Path.GetFileName(lastWorkbookPath), stream, cancellationToken)
                    .ConfigureAwait(false);
                workbook.SourcePath = lastWorkbookPath;
            }
            catch
            {
                workbook = null;
            }
        }

        return BuildWorkspace(savedDefinitions, workbook, lastWorkbookPath);
    }

    public async Task<ImportWorkflowRegistryWorkspace> AnalyzeWorkbookFromPathAsync(
        string workbookPath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(workbookPath))
        {
            throw new AppException("Enter a workbook path before analyzing sheet mappings.");
        }

        var normalizedPath = workbookPath.Trim();
        if (!File.Exists(normalizedPath))
        {
            throw new AppException($"Workbook not found at '{normalizedPath}'.");
        }

        await using var stream = File.OpenRead(normalizedPath);
        var workbook = await _metadataReader
            .ReadAsync(Path.GetFileName(normalizedPath), stream, cancellationToken)
            .ConfigureAwait(false);
        workbook.SourcePath = normalizedPath;

        await _repository.SaveLastWorkbookPathAsync(normalizedPath, cancellationToken).ConfigureAwait(false);
        var savedDefinitions = await LoadSavedDefinitionsAsync(cancellationToken).ConfigureAwait(false);
        return BuildWorkspace(savedDefinitions, workbook, normalizedPath);
    }

    public async Task<ImportWorkflowRegistryWorkspace> AnalyzeWorkbookAsync(
        string fileName,
        Stream stream,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new AppException("Select a workbook before analyzing sheet mappings.");
        }

        var workbook = await _metadataReader.ReadAsync(fileName, stream, cancellationToken).ConfigureAwait(false);
        workbook.SourcePath = fileName;
        var savedDefinitions = await LoadSavedDefinitionsAsync(cancellationToken).ConfigureAwait(false);
        var lastWorkbookPath = await _repository.GetLastWorkbookPathAsync(cancellationToken).ConfigureAwait(false) ?? string.Empty;

        return BuildWorkspace(savedDefinitions, workbook, lastWorkbookPath);
    }

    public async Task<IReadOnlyList<ImportWorkflowDefinition>> SaveMappingsAsync(
        IReadOnlyCollection<ImportWorkflowDefinition> mappings,
        string userName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new AppException("User context is required to save import workflow definitions.");
        }

        var sanitized = mappings
            .Where(item => !string.IsNullOrWhiteSpace(item.WorkflowName))
            .Select(item =>
            {
                var workflowName = item.WorkflowName.Trim();
                if (string.IsNullOrWhiteSpace(workflowName))
                {
                    throw new AppException("Workflow name is required.");
                }

                var target = ResolveTargetDefinition(workflowName)
                             ?? throw new AppException($"Workflow '{workflowName}' is not registered.");

                var sheetName = item.SheetName.Trim();
                if (string.IsNullOrWhiteSpace(sheetName))
                {
                    return null;
                }

                return new ImportWorkflowDefinitionRecord
                {
                    Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
                    SheetName = sheetName,
                    WorkflowName = target.WorkflowName,
                    ValidationProfile = target.ValidationProfile,
                    CommitStrategy = target.CommitStrategy,
                    IsEnabled = item.IsEnabled,
                    ModifiedBy = userName.Trim(),
                    ModifiedOnUtc = DateTime.UtcNow
                };
            })
            .Where(item => item is not null)
            .Select(item => item!)
            .GroupBy(item => item.WorkflowName, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.Last())
            .ToList();

        if (sanitized.Count == 0)
        {
            throw new AppException("No sheet mappings were submitted.");
        }

        var duplicateSheets = sanitized
            .GroupBy(item => item.SheetName, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        if (duplicateSheets.Count > 0)
        {
            throw new AppException($"A sheet can only be mapped once. Duplicate selections: {string.Join(", ", duplicateSheets)}");
        }

        await _repository.UpsertAsync(sanitized, cancellationToken).ConfigureAwait(false);
        return await LoadSavedDefinitionsAsync(cancellationToken).ConfigureAwait(false);
    }

    private ImportWorkflowRegistryWorkspace BuildWorkspace(
        IReadOnlyList<ImportWorkflowDefinition> savedDefinitions,
        WorkbookMetadata? workbook,
        string lastWorkbookPath)
    {
        var workbookSheetLookup = workbook?.Sheets.ToDictionary(item => item.SheetName, StringComparer.OrdinalIgnoreCase)
                                 ?? new Dictionary<string, WorkbookSheetMetadata>(StringComparer.OrdinalIgnoreCase);
        var savedByWorkflow = savedDefinitions.ToDictionary(item => item.WorkflowName, StringComparer.OrdinalIgnoreCase);
        var proposedByWorkflow = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var proposedDefinitions = new List<ImportWorkflowDefinition>();

        if (workbook is not null)
        {
            foreach (var sheet in workbook.Sheets)
            {
                var workflowName = ResolveWorkflowName(sheet.SheetName);
                if (!string.IsNullOrWhiteSpace(workflowName) && !proposedByWorkflow.ContainsKey(workflowName))
                {
                    proposedByWorkflow[workflowName] = sheet.SheetName;
                }
            }
        }

        foreach (var target in TargetDefinitions.OrderBy(item => item.DisplayName, StringComparer.OrdinalIgnoreCase))
        {
            savedByWorkflow.TryGetValue(target.WorkflowName, out var saved);
            proposedByWorkflow.TryGetValue(target.WorkflowName, out var proposedSheetName);

            var selectedSheetName = !string.IsNullOrWhiteSpace(proposedSheetName)
                ? proposedSheetName
                : workbookSheetLookup.ContainsKey(saved?.SheetName ?? string.Empty)
                    ? saved!.SheetName
                    : string.Empty;

            proposedDefinitions.Add(new ImportWorkflowDefinition
            {
                Id = saved?.Id ?? Guid.Empty,
                SheetName = selectedSheetName,
                WorkflowName = target.WorkflowName,
                ValidationProfile = target.ValidationProfile,
                CommitStrategy = target.CommitStrategy,
                IsEnabled = saved?.IsEnabled ?? !string.IsNullOrWhiteSpace(selectedSheetName),
                ModifiedBy = saved?.ModifiedBy ?? string.Empty,
                ModifiedOnUtc = saved?.ModifiedOnUtc ?? DateTime.MinValue
            });
        }

        return new ImportWorkflowRegistryWorkspace
        {
            Workbook = workbook,
            LastWorkbookPath = lastWorkbookPath,
            SavedDefinitions = savedDefinitions,
            ProposedDefinitions = proposedDefinitions,
            AvailableTargets = TargetDefinitions
        };
    }

    private async Task<IReadOnlyList<ImportWorkflowDefinition>> LoadSavedDefinitionsAsync(CancellationToken cancellationToken)
    {
        var records = await _repository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return records
            .OrderBy(item => item.SheetName, StringComparer.OrdinalIgnoreCase)
            .Select(item => new ImportWorkflowDefinition
            {
                Id = item.Id,
                SheetName = item.SheetName,
                WorkflowName = item.WorkflowName,
                ValidationProfile = item.ValidationProfile,
                CommitStrategy = item.CommitStrategy,
                IsEnabled = item.IsEnabled,
                ModifiedBy = item.ModifiedBy,
                ModifiedOnUtc = item.ModifiedOnUtc
            })
            .ToList();
    }

    private static ImportWorkflowTargetDefinition? ResolveTargetDefinition(string workflowName)
    {
        return TargetDefinitions.FirstOrDefault(item => string.Equals(item.WorkflowName, workflowName, StringComparison.OrdinalIgnoreCase));
    }

    private static string ResolveWorkflowName(string sheetName)
    {
        if (SheetAliases.TryGetValue(sheetName.Trim(), out var workflowName))
        {
            return workflowName;
        }

        return string.Empty;
    }

    private static ImportWorkflowTargetDefinition CreateTarget(
        string workflowName,
        string displayName,
        string validationProfile,
        string commitStrategy)
    {
        return new ImportWorkflowTargetDefinition
        {
            WorkflowName = workflowName,
            DisplayName = displayName,
            ValidationProfile = validationProfile,
            CommitStrategy = commitStrategy
        };
    }
}
