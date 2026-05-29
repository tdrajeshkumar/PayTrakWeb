using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Dtos;
using PayTrakWeb.Business.Imports.EmployeeImports.Models;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Services;

public sealed class EmployeeImportWorkflowService : IEmployeeImportWorkflowService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IImportDefinitionRegistry _definitionRegistry;
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportWorkflowGuard _workflowGuard;
    private readonly IImportAuditRepository _auditRepository;
    private readonly IEmployeeImportStageRepository _stageRepository;
    private readonly IEmployeeService _employeeService;
    private readonly IEnumerable<IEmployeeImportCommitStrategy> _commitStrategies;
    private readonly ImportProcessingOptions _processingOptions;
    private readonly ILogger<EmployeeImportWorkflowService> _logger;

    public EmployeeImportWorkflowService(
        IImportDefinitionRegistry definitionRegistry,
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportWorkflowGuard workflowGuard,
        IImportAuditRepository auditRepository,
        IEmployeeImportStageRepository stageRepository,
        IEmployeeService employeeService,
        IEnumerable<IEmployeeImportCommitStrategy> commitStrategies,
        IOptions<ImportProcessingOptions> processingOptions,
        ILogger<EmployeeImportWorkflowService> logger)
    {
        _definitionRegistry = definitionRegistry;
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _workflowGuard = workflowGuard;
        _auditRepository = auditRepository;
        _stageRepository = stageRepository;
        _employeeService = employeeService;
        _commitStrategies = commitStrategies;
        _processingOptions = processingOptions.Value;
        _logger = logger;
    }

    public async Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!ImportTypes.IsEmployeeImportType(request.ImportType))
        {
            throw new AppException("Use a valid employee import type: NewJoinee, ExistingEmployee, or EmployeeOtherInformation.");
        }

        var changeMode = ResolveChangeMode(request.ImportType, request.ChangeMode);

        var session = await _orchestrationService.CreateSessionAsync(
            new ImportExecutionContext
            {
                WorkflowName = request.ImportType,
                WorkflowFamily = request.WorkflowFamily ?? WorkflowFamily.EmployeeImport,
                ChangeMode = changeMode,
                WorkspaceHostType = request.WorkspaceHostType ?? WorkspaceHostType.PureImportWorkspace
            },
            request.UploadedBy,
            request.PayGroupId,
            request.WageDateFrom,
            request.WageDateTo,
            cancellationToken).ConfigureAwait(false);

        await WriteAuditAsync(session, "CreateSession", $"Employee import session created for workflow {request.ImportType}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        EnsureValidUpload(file);
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureEmployeeImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Upload");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Uploaded);

        var filePath = await _fileStorageService.SaveAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
        session.FileName = file.FileName;
        session.StoredFileName = file.FileName;
        session.StoredFilePath = filePath;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Uploaded, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Upload", $"Workbook '{file.FileName}' uploaded ({file.Length} bytes).", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureEmployeeImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Validate");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.SchemaValidated);

        var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var rows = await BuildStageRowsAsync(session, workbook, cancellationToken).ConfigureAwait(false);
        UpdateSessionMetrics(session, rows);
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.SchemaValidated, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Validate", $"Validation completed. ParsedRows={rows.Count}, InvalidRows={session.InvalidRows}.", cancellationToken).ConfigureAwait(false);

        return new ImportValidationResponseDto
        {
            IsValid = rows.All(IsValidRow),
            TotalRows = rows.Count,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            DuplicateRows = rows.Count(row => row.IsDuplicate),
            Errors = rows.Where(row => !IsValidRow(row)).Select(row => $"Row {row.RowNumber}: {row.ValidationMessage}").ToList()
        };
    }

    public async Task<ImportSessionDto> StageAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureEmployeeImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Stage");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Staged);

        var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var rows = await BuildStageRowsAsync(session, workbook, cancellationToken).ConfigureAwait(false);
        await _stageRepository.ClearAsync(sessionId, cancellationToken).ConfigureAwait(false);
        await _stageRepository.BulkInsertAsync(
            sessionId,
            rows.Select(MapRecord).ToList(),
            cancellationToken).ConfigureAwait(false);

        UpdateSessionMetrics(session, rows);
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Staged, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Stage", $"Employee import staged with {rows.Count} rows.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<EmployeeImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureEmployeeImportSession(session);
        var rows = await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return new EmployeeImportReviewResult
        {
            Session = session,
            Rows = rows.Select(MapReviewRow).ToList()
        };
    }

    public async Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureEmployeeImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Commit");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Committed);

        var rows = (await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false))
            .Select(MapStageRow)
            .ToList();

        if (rows.Count == 0)
        {
            throw new AppException("There are no staged employee rows to commit.");
        }

        if (rows.Any(row => !IsValidRow(row)))
        {
            throw new AppException("Fix validation errors before committing this employee import session.");
        }

        var strategy = _commitStrategies.FirstOrDefault(item => string.Equals(item.ImportType, session.ImportType, StringComparison.OrdinalIgnoreCase))
                       ?? throw new AppException($"No employee import commit strategy is registered for workflow '{session.ImportType}'.");

        var committedCount = await strategy.CommitAsync(session, rows, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Committed, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Commit", $"Employee import committed successfully. Rows={committedCount}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    internal static bool IsValidRow(EmployeeImportStageRow row)
    {
        return string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase);
    }

    internal static EmployeeSaveRequestDto BuildSaveRequest(IReadOnlyDictionary<string, string> fields, EmployeeDto? existing)
    {
        var request = existing is null ? new EmployeeSaveRequestDto() : MapExisting(existing);
        request.EmployeeCode = GetValue(fields, "EmpCode", request.EmployeeCode);
        request.ClientCode = GetValue(fields, "ClientCode", request.ClientCode);
        request.FirstName = GetValue(fields, "Name", request.FirstName);
        request.MiddleName = GetValue(fields, "MiddleName", request.MiddleName);
        request.LastName = GetValue(fields, "LastName", request.LastName);
        request.Gender = GetValue(fields, "Gender", request.Gender);
        request.Dob = GetDateValue(fields, "DOB", request.Dob);
        request.Doj = GetDateValue(fields, "DOJ", request.Doj);
        request.JoiningAppliedFrom = GetDateValue(fields, "JoiningAppliedFrom", request.JoiningAppliedFrom);
        request.Dol = GetDateValue(fields, "DOL", request.Dol);
        request.Dor = GetDateValue(fields, "DOR", request.Dor);
        request.DolStatus = GetBoolValue(fields, "DOLStatus", request.DolStatus);
        request.DorStatus = GetBoolValue(fields, "DORStatus", request.DorStatus);
        request.PayGroupId = GetIntValue(fields, "PayGroupId", request.PayGroupId);
        request.LeaveGroupId = GetIntValue(fields, "LeaveGroupId", request.LeaveGroupId);
        request.DepartmentId = GetIntValue(fields, "DepartmentId", request.DepartmentId);
        request.CostCenterId = GetIntValue(fields, "CostCenterId", request.CostCenterId);
        request.GradeId = GetIntValue(fields, "GradeId", request.GradeId);
        request.DivisionId = GetIntValue(fields, "DivisionId", request.DivisionId);
        request.DesignationId = GetIntValue(fields, "DesignationId", request.DesignationId);
        request.CategoryId = GetIntValue(fields, "CategoryId", request.CategoryId);
        request.LocationId = GetIntValue(fields, "LocationId", request.LocationId);
        request.PtLocationId = GetIntValue(fields, "PtLocationId", request.PtLocationId);
        request.TdsLocationId = GetIntValue(fields, "TdsLocationId", request.TdsLocationId);
        request.StateId = GetIntValue(fields, "StateId", request.StateId);
        request.PayModeId = GetIntValue(fields, "PayModeId", request.PayModeId);
        request.BankId = GetIntValue(fields, "BankId", request.BankId);
        request.AccountNo = GetValue(fields, "ACNo", request.AccountNo);
        request.IfscCode = GetValue(fields, "IFSCCode", request.IfscCode);
        request.PfNo = GetValue(fields, "PFNo", request.PfNo);
        request.UanNo = GetValue(fields, "UANNo", request.UanNo);
        request.AadhaarNo = GetValue(fields, "AadhaarNo", request.AadhaarNo);
        request.EsiNo = GetValue(fields, "ESINo", request.EsiNo);
        request.FatherName = GetValue(fields, "FatherName", request.FatherName);
        request.CompanyAddress1 = GetValue(fields, "CompanyAddress1", request.CompanyAddress1);
        request.CompanyAddress2 = GetValue(fields, "CompanyAddress2", request.CompanyAddress2);
        request.CompanyCity = GetValue(fields, "CompanyCity", request.CompanyCity);
        request.CompanyState = GetValue(fields, "CompanyState", request.CompanyState);
        request.Email = GetValue(fields, "OfficialEmailId", request.Email);
        request.MaritalStatusId = GetIntValue(fields, "MaritalStatusId", request.MaritalStatusId);
        request.NoOfChildren = GetNullableIntValue(fields, "NoOfChildren", request.NoOfChildren);
        request.ReimbursementPayModeId = GetIntValue(fields, "ReimbursementPayModeId", request.ReimbursementPayModeId);
        request.ReimbursementBankId = GetIntValue(fields, "ReimbursementBankId", request.ReimbursementBankId);
        request.ReimbursementAcNo = GetValue(fields, "ReimbursementAcNo", request.ReimbursementAcNo);
        request.ReimbursementIfscCode = GetValue(fields, "ReimbursementIFSCCode", request.ReimbursementIfscCode);
        request.PreCompanyPfNo = GetValue(fields, "PreCompanyPFNo", request.PreCompanyPfNo);
        request.PreCompanyUanNo = GetValue(fields, "PreCompanyUANNo", request.PreCompanyUanNo);
        request.NewJoineePensionEligibility = GetBoolValue(fields, "NewJoineePensionEligibility", request.NewJoineePensionEligibility);
        request.ProcessStatusId = GetIntValue(fields, "ProcessStatusId", request.ProcessStatusId);
        request.ActiveStatusId = GetIntValue(fields, "ActiveStatusId", request.ActiveStatusId);
        request.IncEffectiveFrom = GetDateValue(fields, "EffectiveFrom", request.IncEffectiveFrom);
        request.IncAppliedFrom = GetDateValue(fields, "AppliedFrom", request.IncAppliedFrom);
        request.PanNo = GetValue(fields, "PANNo", request.PanNo);
        request.LevelGroupId = GetIntValue(fields, "LevelGroupId", request.LevelGroupId);
        request.PfApplicable = GetBoolValue(fields, "IsPFApplicable", request.PfApplicable);
        request.EsiApplicable = GetBoolValue(fields, "IsESIApplicable", request.EsiApplicable);
        request.PensionApplicable = GetBoolValue(fields, "IsPensionApplicable", request.PensionApplicable);
        request.Col1 = GetValue(fields, "Col1", request.Col1);
        request.Col2 = GetValue(fields, "Col2", request.Col2);
        request.Col3 = GetValue(fields, "Col3", request.Col3);
        request.Col4 = GetValue(fields, "Col4", request.Col4);
        request.Col5 = GetValue(fields, "Col5", request.Col5);
        request.Col6 = GetValue(fields, "Col6", request.Col6);
        request.Col7 = GetValue(fields, "Col7", request.Col7);
        request.Col8 = GetValue(fields, "Col8", request.Col8);
        request.Col9 = GetValue(fields, "Col9", request.Col9);
        request.Col10 = GetValue(fields, "Col10", request.Col10);
        return request;
    }

    private async Task<ImportWorkbookResult> ReadWorkbookAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<EmployeeImportStageRow>> BuildStageRowsAsync(ImportSession session, ImportWorkbookResult workbook, CancellationToken cancellationToken)
    {
        var definition = _definitionRegistry.Get(session.ImportType);
        var headers = workbook.Headers.Select(item => item.Trim()).Where(item => !string.IsNullOrWhiteSpace(item)).ToList();
        foreach (var required in definition.RequiredHeaders)
        {
            if (!headers.Contains(required, StringComparer.OrdinalIgnoreCase))
            {
                throw new AppException($"The workbook is missing required header '{required}'.");
            }
        }

        var unsupported = headers.Where(item => !EmployeeImportFieldSets.SupportedHeaders.Contains(item)).ToList();
        if (unsupported.Count > 0 && !definition.AllowUnexpectedHeaders)
        {
            throw new AppException($"Unsupported employee import headers found: {string.Join(", ", unsupported)}.");
        }

        var lookups = await _employeeService.GetEmployeeMasterLookupsAsync(cancellationToken).ConfigureAwait(false);
        var duplicateMap = workbook.Rows
            .Select((row, index) => new { Index = index + 1, EmployeeCode = GetCellString(row, "EmpCode") })
            .Where(item => !string.IsNullOrWhiteSpace(item.EmployeeCode))
            .GroupBy(item => item.EmployeeCode, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Index).ToHashSet(), StringComparer.OrdinalIgnoreCase);

        var result = new List<EmployeeImportStageRow>();
        for (var index = 0; index < workbook.Rows.Count; index++)
        {
            var rawRow = workbook.Rows[index];
            var fields = headers.ToDictionary(header => header, header => GetCellString(rawRow, header), StringComparer.OrdinalIgnoreCase);
            var employeeCode = GetValue(fields, "EmpCode", string.Empty);
            var errors = await ValidateRowAsync(session.ImportType, fields, lookups, cancellationToken).ConfigureAwait(false);
            var isDuplicate = !string.IsNullOrWhiteSpace(employeeCode)
                              && duplicateMap.TryGetValue(employeeCode, out var rowNumbers)
                              && rowNumbers.Count > 1;
            if (isDuplicate)
            {
                errors.Add("Duplicate employee code in workbook.");
            }

            result.Add(new EmployeeImportStageRow
            {
                SessionId = session.SessionId,
                RowNumber = index + 1,
                EmployeeCode = employeeCode,
                ValidationStatus = errors.Count == 0 ? "Valid" : "Invalid",
                ValidationMessage = string.Join(" ", errors),
                IsDuplicate = isDuplicate,
                Fields = ResolveFieldIds(fields, lookups)
            });
        }

        return result;
    }

    private async Task<List<string>> ValidateRowAsync(string importType, Dictionary<string, string> fields, EmployeeMasterLookupsDto lookups, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var employeeCode = GetValue(fields, "EmpCode", string.Empty);
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            errors.Add("Employee code is required.");
            return errors;
        }

        var existing = await _employeeService.GetByEmployeeCodeAsync(employeeCode, cancellationToken).ConfigureAwait(false);
        if (string.Equals(importType, ImportTypes.NewJoinee, StringComparison.OrdinalIgnoreCase))
        {
            if (existing is not null)
            {
                errors.Add("Employee code already exists.");
            }

            ValidateRequired(fields, "Name", "Employee name", errors);
            ValidateRequired(fields, "Gender", "Gender", errors);
            ValidateRequired(fields, "DOB", "Date of birth", errors);
            ValidateRequired(fields, "DOJ", "Date of joining", errors);
            ValidateRequired(fields, "PayGroupName", "Pay group", errors);
            ValidateRequired(fields, "PayModeName", "Pay mode", errors);
        }
        else
        {
            if (existing is null)
            {
                errors.Add("Employee code not found.");
            }

            var hasUpdatableField = fields.Any(item =>
                !string.IsNullOrWhiteSpace(item.Value)
                && IsAllowedPatchField(importType, item.Key));
            if (!hasUpdatableField)
            {
                errors.Add("No updatable values were supplied.");
            }
        }

        ValidateDate(fields, "DOB", "Date of birth", errors);
        ValidateDate(fields, "DOJ", "Date of joining", errors);
        ValidateDate(fields, "JoiningAppliedFrom", "Joining applied from", errors);
        ValidateDate(fields, "DOL", "Date of leaving", errors);
        ValidateDate(fields, "DOR", "Date of resignation", errors);
        ValidateDate(fields, "EffectiveFrom", "Effective from", errors);
        ValidateDate(fields, "AppliedFrom", "Applied from", errors);
        ValidateInt(fields, "NoOfChildren", "No of children", errors);
        ValidateLookup(fields, "PayGroupName", "Pay group", lookups.PayGroups, errors);
        ValidateLookup(fields, "LeaveGroupName", "Leave group", lookups.LeaveGroups, errors);
        ValidateLookup(fields, "DepartmentName", "Department", lookups.Departments, errors);
        ValidateLookup(fields, "CostCentreName", "Cost centre", lookups.CostCenters, errors);
        ValidateLookup(fields, "GradeName", "Grade", lookups.Grades, errors);
        ValidateLookup(fields, "DivisionName", "Division", lookups.Divisions, errors);
        ValidateLookup(fields, "DesignationName", "Designation", lookups.Designations, errors);
        ValidateLookup(fields, "CategoryName", "Category", lookups.Categories, errors);
        ValidateLookup(fields, "LocationName", "Location", lookups.Locations, errors);
        ValidateLookup(fields, "PTLocationName", "PT location", lookups.PtLocations, errors);
        ValidateLookup(fields, "TDSLocationName", "TDS location", lookups.TdsLocations, errors);
        ValidateLookup(fields, "PayModeName", "Pay mode", lookups.PayModes, errors);
        ValidateLookup(fields, "Bank", "Bank", lookups.Banks, errors);
        ValidateLookup(fields, "ReimbursementPayMode", "Reimbursement pay mode", lookups.PayModes, errors);
        ValidateLookup(fields, "ReimbursementBank", "Reimbursement bank", lookups.Banks, errors);
        ValidateLookup(fields, "MaritalStatus", "Marital status", lookups.MaritalStatuses, errors);
        ValidateLookup(fields, "ProcessStatus", "Process status", lookups.ProcessStatuses, errors);
        ValidateLookup(fields, "Active", "Active status", lookups.ActiveStatuses, errors);
        ValidateLookup(fields, "Title", "Title", lookups.Titles, errors);
        ValidateLookup(fields, "LevelGroupName", "Level group", lookups.Levels, errors);
        return errors;
    }

    private static ChangeMode ResolveChangeMode(string importType, ChangeMode requestedMode)
    {
        return importType switch
        {
            var type when string.Equals(type, ImportTypes.NewJoinee, StringComparison.OrdinalIgnoreCase) => ChangeMode.Insert,
            var type when string.Equals(type, ImportTypes.ExistingEmployee, StringComparison.OrdinalIgnoreCase) => ChangeMode.Edit,
            var type when string.Equals(type, ImportTypes.EmployeeOtherInformation, StringComparison.OrdinalIgnoreCase) => ChangeMode.Edit,
            _ => requestedMode
        };
    }

    private static bool IsAllowedPatchField(string importType, string key)
    {
        if (string.Equals(key, "EmpCode", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (string.Equals(importType, ImportTypes.ExistingEmployee, StringComparison.OrdinalIgnoreCase))
        {
            return EmployeeImportFieldSets.ExistingEmployeePatchHeaders.Contains(key);
        }

        return EmployeeImportFieldSets.OtherInformationPatchHeaders.Contains(key);
    }

    private Dictionary<string, string> ResolveFieldIds(Dictionary<string, string> fields, EmployeeMasterLookupsDto lookups)
    {
        var resolved = new Dictionary<string, string>(fields, StringComparer.OrdinalIgnoreCase);
        ResolveLookup(resolved, "PayGroupName", "PayGroupId", lookups.PayGroups);
        ResolveLookup(resolved, "LeaveGroupName", "LeaveGroupId", lookups.LeaveGroups);
        ResolveLookup(resolved, "DepartmentName", "DepartmentId", lookups.Departments);
        ResolveLookup(resolved, "CostCentreName", "CostCenterId", lookups.CostCenters);
        ResolveLookup(resolved, "GradeName", "GradeId", lookups.Grades);
        ResolveLookup(resolved, "DivisionName", "DivisionId", lookups.Divisions);
        ResolveLookup(resolved, "DesignationName", "DesignationId", lookups.Designations);
        ResolveLookup(resolved, "CategoryName", "CategoryId", lookups.Categories);
        ResolveLookup(resolved, "LocationName", "LocationId", lookups.Locations);
        ResolveLookup(resolved, "PTLocationName", "PtLocationId", lookups.PtLocations);
        ResolveLookup(resolved, "TDSLocationName", "TdsLocationId", lookups.TdsLocations);
        ResolveLookup(resolved, "PayModeName", "PayModeId", lookups.PayModes);
        ResolveLookup(resolved, "Bank", "BankId", lookups.Banks);
        ResolveLookup(resolved, "ReimbursementPayMode", "ReimbursementPayModeId", lookups.PayModes);
        ResolveLookup(resolved, "ReimbursementBank", "ReimbursementBankId", lookups.Banks);
        ResolveLookup(resolved, "MaritalStatus", "MaritalStatusId", lookups.MaritalStatuses);
        ResolveLookup(resolved, "ProcessStatus", "ProcessStatusId", lookups.ProcessStatuses);
        ResolveLookup(resolved, "Active", "ActiveStatusId", lookups.ActiveStatuses);
        ResolveLookup(resolved, "Title", "TitleId", lookups.Titles);
        ResolveLookup(resolved, "LevelGroupName", "LevelGroupId", lookups.Levels);
        return resolved;
    }

    private static void ResolveLookup(Dictionary<string, string> fields, string sourceKey, string targetKey, IReadOnlyList<LookupItemDto> lookups)
    {
        var sourceValue = GetValue(fields, sourceKey, string.Empty);
        if (string.IsNullOrWhiteSpace(sourceValue))
        {
            return;
        }

        var match = lookups.FirstOrDefault(item => string.Equals(item.Name, sourceValue, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            fields[targetKey] = match.Id.ToString(CultureInfo.InvariantCulture);
        }
    }

    private static void ValidateRequired(Dictionary<string, string> fields, string key, string label, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(GetValue(fields, key, string.Empty)))
        {
            errors.Add($"{label} is required.");
        }
    }

    private static void ValidateDate(Dictionary<string, string> fields, string key, string label, List<string> errors)
    {
        var value = GetValue(fields, key, string.Empty);
        if (!string.IsNullOrWhiteSpace(value) && !DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            errors.Add($"{label} is not a valid date.");
        }
    }

    private static void ValidateInt(Dictionary<string, string> fields, string key, string label, List<string> errors)
    {
        var value = GetValue(fields, key, string.Empty);
        if (!string.IsNullOrWhiteSpace(value) && !int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            errors.Add($"{label} is not a valid number.");
        }
    }

    private static void ValidateLookup(Dictionary<string, string> fields, string key, string label, IReadOnlyList<LookupItemDto> lookups, List<string> errors)
    {
        var value = GetValue(fields, key, string.Empty);
        if (!string.IsNullOrWhiteSpace(value)
            && !lookups.Any(item => string.Equals(item.Name, value, StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add($"{label} '{value}' was not found.");
        }
    }

    private static string GetCellString(Dictionary<string, object?> row, string header)
    {
        return row.TryGetValue(header, out var value)
            ? Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
            : string.Empty;
    }

    private static void UpdateSessionMetrics(ImportSession session, IReadOnlyList<EmployeeImportStageRow> rows)
    {
        session.TotalRows = rows.Count;
        session.ValidRows = rows.Count(IsValidRow);
        session.InvalidRows = rows.Count(row => !IsValidRow(row));
        session.HasDuplicates = rows.Any(row => row.IsDuplicate);
    }

    private static EmployeeImportStageRecord MapRecord(EmployeeImportStageRow row)
    {
        return new EmployeeImportStageRecord
        {
            SessionId = row.SessionId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            ValidationStatus = row.ValidationStatus,
            ValidationMessage = row.ValidationMessage,
            IsDuplicate = row.IsDuplicate,
            PayloadJson = JsonSerializer.Serialize(row.Fields, JsonOptions)
        };
    }

    private static EmployeeImportStageRow MapStageRow(EmployeeImportStageRecord row)
    {
        return new EmployeeImportStageRow
        {
            SessionId = row.SessionId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            ValidationStatus = row.ValidationStatus,
            ValidationMessage = row.ValidationMessage,
            IsDuplicate = row.IsDuplicate,
            Fields = JsonSerializer.Deserialize<Dictionary<string, string>>(row.PayloadJson, JsonOptions) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        };
    }

    private static EmployeeImportReviewRowDto MapReviewRow(EmployeeImportStageRecord row)
    {
        return new EmployeeImportReviewRowDto
        {
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            ValidationStatus = row.ValidationStatus,
            ValidationMessage = row.ValidationMessage,
            IsDuplicate = row.IsDuplicate,
            Fields = JsonSerializer.Deserialize<Dictionary<string, string>>(row.PayloadJson, JsonOptions) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        };
    }

    private static ImportSessionDto MapSession(ImportSession session)
    {
        return new ImportSessionDto
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            FileName = session.FileName,
            WorkflowFamily = session.WorkflowFamily,
            ChangeMode = session.ChangeMode,
            WorkspaceHostType = session.WorkspaceHostType,
            WorkflowState = session.WorkflowState,
            TotalRows = session.TotalRows,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            HasDuplicates = session.HasDuplicates,
            PayGroupId = session.PayGroupId,
            WageDateFrom = session.WageDateFrom,
            WageDateTo = session.WageDateTo,
            IsBackgroundExecutionEnabled = session.IsBackgroundExecutionEnabled,
            ProcessingNode = session.ProcessingNode,
            ProcessingStartedOn = session.ProcessingStartedOn
        };
    }

    private static EmployeeSaveRequestDto MapExisting(EmployeeDto existing)
    {
        return new EmployeeSaveRequestDto
        {
            Id = existing.Id,
            EmployeeCode = existing.EmployeeCode,
            ClientCode = existing.ClientCode,
            ActiveStatusId = existing.Personal.ActiveStatusId,
            TitleId = existing.Personal.TitleId,
            FirstName = existing.Personal.FirstName,
            MiddleName = existing.Personal.MiddleName,
            LastName = existing.Personal.LastName,
            Dob = existing.Personal.Dob,
            Doj = existing.Personal.Doj,
            JoiningAppliedFrom = existing.Personal.JoiningAppliedFrom,
            Dor = existing.Personal.Dor,
            Dol = existing.Personal.Dol,
            DolStatus = existing.Personal.DolStatus,
            DorStatus = existing.Personal.DorStatus,
            Gender = existing.Personal.Gender,
            PayModeId = existing.Statutory.PayModeId,
            BankId = existing.Statutory.BankId,
            AccountNo = existing.Statutory.AccountNo,
            IfscCode = existing.Statutory.IfscCode,
            PfNo = existing.Statutory.PfNo,
            UanNo = existing.Statutory.UanNo,
            EsiNo = existing.Statutory.EsiNo,
            PanNo = existing.Statutory.PanNo,
            AadhaarNo = existing.Statutory.AadhaarNo,
            ReimbursementPayModeId = existing.Statutory.ReimbursementPayModeId,
            ReimbursementBankId = existing.Statutory.ReimbursementBankId,
            ReimbursementAcNo = existing.Statutory.ReimbursementAcNo,
            ReimbursementIfscCode = existing.Statutory.ReimbursementIfscCode,
            IncEffectiveFrom = existing.Official.IncEffectiveFrom,
            IncAppliedFrom = existing.Official.IncAppliedFrom,
            FatherName = existing.Personal.FatherName,
            Email = existing.Personal.Email,
            MaritalStatusId = existing.Personal.MaritalStatusId,
            NoOfChildren = existing.Personal.NoOfChildren,
            ProcessStatusId = existing.Personal.ProcessStatusId,
            PayGroupId = existing.Official.PayGroupId,
            LeaveGroupId = existing.Official.LeaveGroupId,
            DepartmentId = existing.Official.DepartmentId,
            DesignationId = existing.Official.DesignationId,
            LevelGroupId = existing.Official.LevelGroupId,
            GradeId = existing.Official.GradeId,
            CategoryId = existing.Official.CategoryId,
            DivisionId = existing.Official.DivisionId,
            CostCenterId = existing.Official.CostCenterId,
            StateId = existing.Official.StateId,
            LocationId = existing.Official.LocationId,
            PtLocationId = existing.Official.PtLocationId,
            TdsLocationId = existing.Official.TdsLocationId,
            CompanyAddress1 = existing.Official.CompanyAddress1,
            CompanyAddress2 = existing.Official.CompanyAddress2,
            CompanyCity = existing.Official.CompanyCity,
            CompanyState = existing.Official.CompanyState,
            PreCompanyPfNo = existing.Official.PreCompanyPfNo,
            PreCompanyUanNo = existing.Official.PreCompanyUanNo,
            NewJoineePensionEligibility = existing.Official.NewJoineePensionEligibility,
            PfApplicable = existing.Statutory.PfApplicable,
            EsiApplicable = existing.Statutory.EsiApplicable,
            PensionApplicable = existing.Statutory.PensionApplicable,
            Col1 = existing.Common.Col1,
            Col2 = existing.Common.Col2,
            Col3 = existing.Common.Col3,
            Col4 = existing.Common.Col4,
            Col5 = existing.Common.Col5,
            Col6 = existing.Common.Col6,
            Col7 = existing.Common.Col7,
            Col8 = existing.Common.Col8,
            Col9 = existing.Common.Col9,
            Col10 = existing.Common.Col10
        };
    }

    private static string GetValue(IReadOnlyDictionary<string, string> fields, string key, string currentValue)
    {
        return fields.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : currentValue;
    }

    private static int GetIntValue(IReadOnlyDictionary<string, string> fields, string key, int currentValue)
    {
        return fields.TryGetValue(key, out var value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : currentValue;
    }

    private static int? GetNullableIntValue(IReadOnlyDictionary<string, string> fields, string key, int? currentValue)
    {
        return fields.TryGetValue(key, out var value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : currentValue;
    }

    private static DateTime? GetDateValue(IReadOnlyDictionary<string, string> fields, string key, DateTime? currentValue)
    {
        return fields.TryGetValue(key, out var value) && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed
            : currentValue;
    }

    private static bool GetBoolValue(IReadOnlyDictionary<string, string> fields, string key, bool currentValue)
    {
        return fields.TryGetValue(key, out var value) && TryParseBool(value, out var parsed)
            ? parsed
            : currentValue;
    }

    private static bool TryParseBool(string? value, out bool result)
    {
        if (bool.TryParse(value, out result))
        {
            return true;
        }

        if (string.Equals(value, "Y", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "Yes", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "1", StringComparison.OrdinalIgnoreCase))
        {
            result = true;
            return true;
        }

        if (string.Equals(value, "N", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "No", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "0", StringComparison.OrdinalIgnoreCase))
        {
            result = false;
            return true;
        }

        result = false;
        return false;
    }

    private void EnsureValidUpload(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            throw new AppException("Select an Excel workbook to upload.");
        }

        if (file.Length > _processingOptions.MaxUploadFileBytes)
        {
            throw new AppException($"The uploaded workbook exceeds the maximum supported file size of {_processingOptions.MaxUploadFileBytes} bytes.");
        }

        if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("Only .xlsx workbooks are supported for employee import.");
        }
    }

    private static void EnsureEmployeeImportSession(ImportSession session)
    {
        if (!ImportTypes.IsEmployeeImportType(session.ImportType))
        {
            throw new AppException("This session is not an employee import session.");
        }
    }

    private async Task WriteAuditAsync(ImportSession session, string action, string message, CancellationToken cancellationToken)
    {
        await _auditRepository.WriteAsync(new ImportAuditEntry
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            WorkflowState = (int)session.WorkflowState,
            ActionName = action,
            ActionBy = session.UploadedBy,
            ActionOn = DateTime.UtcNow,
            Details = message
        }, cancellationToken).ConfigureAwait(false);
    }
}
