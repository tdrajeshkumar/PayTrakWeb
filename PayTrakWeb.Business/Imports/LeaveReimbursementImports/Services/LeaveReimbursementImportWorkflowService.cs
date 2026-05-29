using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Dtos;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;

public sealed class LeaveReimbursementImportWorkflowService : ILeaveReimbursementImportWorkflowService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IImportDefinitionRegistry _definitionRegistry;
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportWorkflowGuard _workflowGuard;
    private readonly IImportAuditRepository _auditRepository;
    private readonly ILeaveReimbursementImportStageRepository _stageRepository;
    private readonly ILeaveReimbursementImportRepository _importRepository;
    private readonly ILeaveEntryWorkspaceService _leaveEntryWorkspaceService;
    private readonly IEmployeeService _employeeService;
    private readonly IEnumerable<ILeaveReimbursementImportCommitStrategy> _commitStrategies;
    private readonly ImportProcessingOptions _processingOptions;
    private readonly ILogger<LeaveReimbursementImportWorkflowService> _logger;

    public LeaveReimbursementImportWorkflowService(
        IImportDefinitionRegistry definitionRegistry,
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportWorkflowGuard workflowGuard,
        IImportAuditRepository auditRepository,
        ILeaveReimbursementImportStageRepository stageRepository,
        ILeaveReimbursementImportRepository importRepository,
        ILeaveEntryWorkspaceService leaveEntryWorkspaceService,
        IEmployeeService employeeService,
        IEnumerable<ILeaveReimbursementImportCommitStrategy> commitStrategies,
        IOptions<ImportProcessingOptions> processingOptions,
        ILogger<LeaveReimbursementImportWorkflowService> logger)
    {
        _definitionRegistry = definitionRegistry;
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _workflowGuard = workflowGuard;
        _auditRepository = auditRepository;
        _stageRepository = stageRepository;
        _importRepository = importRepository;
        _leaveEntryWorkspaceService = leaveEntryWorkspaceService;
        _employeeService = employeeService;
        _commitStrategies = commitStrategies;
        _processingOptions = processingOptions.Value;
        _logger = logger;
    }

    public async Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!ImportTypes.IsLeaveReimbursementImportType(request.ImportType))
        {
            throw new AppException("Use a valid leave or reimbursement import workflow.");
        }

        if (!request.PayGroupId.HasValue || !request.WageDateFrom.HasValue || !request.WageDateTo.HasValue)
        {
            throw new AppException("Pay group and period are required for leave and reimbursement imports.");
        }

        var family = string.Equals(request.ImportType, ImportTypes.LeaveBalance, StringComparison.OrdinalIgnoreCase)
                     || string.Equals(request.ImportType, ImportTypes.LeaveEntry, StringComparison.OrdinalIgnoreCase)
            ? WorkflowFamily.LeaveImport
            : WorkflowFamily.ReimbursementImport;

        var session = await _orchestrationService.CreateSessionAsync(
            new ImportExecutionContext
            {
                WorkflowName = request.ImportType,
                WorkflowFamily = request.WorkflowFamily ?? family,
                ChangeMode = request.ChangeMode == ChangeMode.Insert ? ChangeMode.Revision : request.ChangeMode,
                WorkspaceHostType = request.WorkspaceHostType ?? WorkspaceHostType.PureImportWorkspace
            },
            request.UploadedBy,
            request.PayGroupId,
            request.WageDateFrom,
            request.WageDateTo,
            cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "CreateSession", $"Leave/reimbursement import session created for {request.ImportType}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        EnsureValidUpload(file);
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureWorkflowSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Upload");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Uploaded);

        var filePath = await _fileStorageService.SaveAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
        session.FileName = file.FileName;
        session.StoredFileName = file.FileName;
        session.StoredFilePath = filePath;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Uploaded, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Upload", $"Workbook '{file.FileName}' uploaded.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureWorkflowSession(session);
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
        EnsureWorkflowSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Stage");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Staged);

        var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var rows = await BuildStageRowsAsync(session, workbook, cancellationToken).ConfigureAwait(false);
        await _stageRepository.ClearAsync(sessionId, cancellationToken).ConfigureAwait(false);
        await _stageRepository.BulkInsertAsync(sessionId, rows.Select(MapRecord).ToList(), cancellationToken).ConfigureAwait(false);
        UpdateSessionMetrics(session, rows);
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Staged, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Stage", $"Leave/reimbursement import staged with {rows.Count} rows.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<LeaveReimbursementImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureWorkflowSession(session);
        var rows = await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return new LeaveReimbursementImportReviewResult
        {
            Session = session,
            Rows = rows.Select(MapReviewRow).ToList()
        };
    }

    public async Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureWorkflowSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Commit");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Committed);

        var rows = (await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false))
            .Select(MapStageRow)
            .ToList();
        if (rows.Count == 0)
        {
            throw new AppException("There are no staged rows to commit.");
        }

        if (rows.Any(row => !IsValidRow(row)))
        {
            throw new AppException("Fix validation errors before committing this import session.");
        }

        var strategy = _commitStrategies.FirstOrDefault(item => string.Equals(item.ImportType, session.ImportType, StringComparison.OrdinalIgnoreCase))
                       ?? throw new AppException($"No commit strategy registered for workflow '{session.ImportType}'.");
        var committed = await strategy.CommitAsync(session, rows, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Committed, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Commit", $"Leave/reimbursement import committed successfully. Rows={committed}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    internal static bool IsValidRow(LeaveReimbursementImportStageRow row)
    {
        return string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase);
    }

    internal static string GetRequiredValue(IReadOnlyDictionary<string, string> fields, string key, string label)
    {
        if (!fields.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new AppException($"{label} is required.");
        }

        return value.Trim();
    }

    internal static decimal GetDecimalValue(IReadOnlyDictionary<string, string> fields, string key, decimal defaultValue = 0)
    {
        if (!fields.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
        {
            return defaultValue;
        }

        return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : defaultValue;
    }

    internal static DateTime? GetDateValue(IReadOnlyDictionary<string, string> fields, string key)
    {
        if (!fields.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;
    }

    internal static bool GetBoolValue(IReadOnlyDictionary<string, string> fields, string key)
    {
        if (!fields.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return bool.TryParse(value, out var parsed)
               ? parsed
               : string.Equals(value, "Y", StringComparison.OrdinalIgnoreCase)
                 || string.Equals(value, "Yes", StringComparison.OrdinalIgnoreCase)
                 || string.Equals(value, "1", StringComparison.OrdinalIgnoreCase);
    }

    internal async Task<Dictionary<string, int>> LoadLeaveTypeMapAsync(CancellationToken cancellationToken)
    {
        var items = await _importRepository.GetLeaveTypesAsync(cancellationToken).ConfigureAwait(false);
        return items
            .SelectMany(item => new[]
            {
                new KeyValuePair<string, int>(item.Name, item.Id),
                new KeyValuePair<string, int>(item.Code, item.Id)
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Key))
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Value, StringComparer.OrdinalIgnoreCase);
    }

    internal async Task<Dictionary<string, int>> LoadReimbursementTypeMapAsync(CancellationToken cancellationToken)
    {
        var items = await _importRepository.GetReimbursementTypesAsync(cancellationToken).ConfigureAwait(false);
        return items
            .SelectMany(item => new[]
            {
                new KeyValuePair<string, int>(item.Name, item.Id),
                new KeyValuePair<string, int>(item.Code, item.Id)
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Key))
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Value, StringComparer.OrdinalIgnoreCase);
    }

    private async Task<ImportWorkbookResult> ReadWorkbookAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<LeaveReimbursementImportStageRow>> BuildStageRowsAsync(ImportSession session, ImportWorkbookResult workbook, CancellationToken cancellationToken)
    {
        var definition = _definitionRegistry.Get(session.ImportType);
        var headers = workbook.Headers.Select(item => item.Trim()).Where(item => !string.IsNullOrWhiteSpace(item)).ToList();
        foreach (var required in definition.RequiredHeaders)
        {
            if (!headers.Contains(required, StringComparer.OrdinalIgnoreCase))
            {
                if (string.Equals(required, "LEAVE_TYPE", StringComparison.OrdinalIgnoreCase)
                    && headers.Contains("LeaveTypeId", StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                throw new AppException($"The workbook is missing required header '{required}'.");
            }
        }

        var unsupported = headers.Where(item => !LeaveReimbursementImportFieldSets.SupportedHeaders.Contains(item)).ToList();
        if (unsupported.Count > 0 && !definition.AllowUnexpectedHeaders)
        {
            throw new AppException($"Unsupported headers found: {string.Join(", ", unsupported)}.");
        }

        var leaveTypeMap = IsLeaveWorkflow(session.ImportType)
            ? await LoadLeaveTypeMapAsync(cancellationToken).ConfigureAwait(false)
            : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var reimbursementTypeMap = IsReimbursementWorkflow(session.ImportType)
            ? await LoadReimbursementTypeMapAsync(cancellationToken).ConfigureAwait(false)
            : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        var duplicateMap = workbook.Rows
            .Select((row, index) => new
            {
                Index = index + 1,
                Key = BuildDuplicateKey(session.ImportType, headers.ToDictionary(header => header, header => GetCellString(row, header), StringComparer.OrdinalIgnoreCase))
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Key))
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Index).ToHashSet(), StringComparer.OrdinalIgnoreCase);

        var result = new List<LeaveReimbursementImportStageRow>();
        for (var i = 0; i < workbook.Rows.Count; i++)
        {
            var fields = headers.ToDictionary(header => header, header => GetCellString(workbook.Rows[i], header), StringComparer.OrdinalIgnoreCase);
            NormalizeAliases(fields);
            var employeeCode = GetCellValue(fields, "EmpCode");
            var errors = await ValidateRowAsync(session, fields, leaveTypeMap, reimbursementTypeMap, cancellationToken).ConfigureAwait(false);
            var duplicateKey = BuildDuplicateKey(session.ImportType, fields);
            var isDuplicate = !string.IsNullOrWhiteSpace(duplicateKey)
                              && duplicateMap.TryGetValue(duplicateKey, out var rowNumbers)
                              && rowNumbers.Count > 1;
            if (isDuplicate)
            {
                errors.Add("Duplicate row in workbook.");
            }

            ResolveLookupIds(fields, leaveTypeMap, reimbursementTypeMap);
            result.Add(new LeaveReimbursementImportStageRow
            {
                SessionId = session.SessionId,
                RowNumber = i + 1,
                EmployeeCode = employeeCode,
                ValidationStatus = errors.Count == 0 ? "Valid" : "Invalid",
                ValidationMessage = string.Join(" ", errors),
                IsDuplicate = isDuplicate,
                Fields = fields
            });
        }

        return result;
    }

    private async Task<List<string>> ValidateRowAsync(
        ImportSession session,
        Dictionary<string, string> fields,
        IReadOnlyDictionary<string, int> leaveTypeMap,
        IReadOnlyDictionary<string, int> reimbursementTypeMap,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var employeeCode = GetCellValue(fields, "EmpCode");
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            errors.Add("Employee code is required.");
            return errors;
        }

        var payGroupId = session.PayGroupId ?? 0;
        var existing = await _employeeService.GetByEmployeeCodeAsync(employeeCode, cancellationToken).ConfigureAwait(false);
        if (existing is null)
        {
            errors.Add("Employee code not found.");
            return errors;
        }

        if (existing.Official.PayGroupId != payGroupId)
        {
            errors.Add("Employee code is not listed in the selected pay group.");
        }

        if (string.Equals(session.ImportType, ImportTypes.LeaveBalance, StringComparison.OrdinalIgnoreCase))
        {
            ValidateLeaveType(fields, leaveTypeMap, errors);
            ValidateDecimal(fields, "OPBAL", errors);
            ValidateDecimal(fields, "AVAILED_LEAVE", errors);
            ValidateDecimal(fields, "LEAVE_ADJUSTMENT", errors);
            ValidateDecimal(fields, "LEAVE_TAKEN", errors);
            ValidateDecimal(fields, "CLBAL", errors);
        }
        else if (string.Equals(session.ImportType, ImportTypes.LeaveEntry, StringComparison.OrdinalIgnoreCase))
        {
            ValidateLeaveType(fields, leaveTypeMap, errors);
            ValidateDate(fields, "FromDate", errors);
            ValidateDate(fields, "ToDate", errors);
            ValidateDate(fields, "CompOffDate", errors);
            ValidateDecimal(fields, "TotalDays", errors);
            ValidateDecimal(fields, "Balance", errors, required: false);
        }
        else if (string.Equals(session.ImportType, ImportTypes.ReimbursementEligibility, StringComparison.OrdinalIgnoreCase))
        {
            ValidateReimbursementType(fields, reimbursementTypeMap, errors);
            ValidateDate(fields, "Effective_From", errors);
            ValidateDecimal(fields, "Annual_Eligibility", errors);
        }
        else if (string.Equals(session.ImportType, ImportTypes.ReimbursementClaim, StringComparison.OrdinalIgnoreCase))
        {
            ValidateReimbursementType(fields, reimbursementTypeMap, errors);
            ValidateDecimal(fields, "BillSubmittedAmount", errors);
            ValidateDecimal(fields, "ApprovedAmount", errors, required: false);
            ValidateDecimal(fields, "RejectedAmount", errors, required: false);
            ValidateDate(fields, "PayDate", errors, required: false);

            var bill = GetDecimalValue(fields, "BillSubmittedAmount");
            var approved = GetDecimalValue(fields, "ApprovedAmount");
            var rejected = GetDecimalValue(fields, "RejectedAmount");
            if (approved > bill)
            {
                errors.Add("ApprovedAmount cannot exceed BillSubmittedAmount.");
            }

            if (rejected > bill)
            {
                errors.Add("RejectedAmount cannot exceed BillSubmittedAmount.");
            }
        }
        else if (string.Equals(session.ImportType, ImportTypes.PreviousYearBalance, StringComparison.OrdinalIgnoreCase))
        {
            ValidateReimbursementType(fields, reimbursementTypeMap, errors);
            ValidateDecimal(fields, "PrevYearBalance", errors);
            ValidateDate(fields, "FYStartDate", errors);
            ValidateDate(fields, "FYEndDate", errors);
            ValidateDate(fields, "PayDate", errors, required: false);
        }

        return errors;
    }

    private static void NormalizeAliases(Dictionary<string, string> fields)
    {
        if (fields.TryGetValue("LeaveTypeId", out var leaveType) && !fields.ContainsKey("LEAVE_TYPE"))
        {
            fields["LEAVE_TYPE"] = leaveType;
        }

        if (fields.TryGetValue("CoffDate", out var coffDate) && !fields.ContainsKey("CompOffDate"))
        {
            fields["CompOffDate"] = coffDate;
        }

        if (fields.TryGetValue("ReasonForLeave", out var reason) && !fields.ContainsKey("Reason"))
        {
            fields["Reason"] = reason;
        }
    }

    private static string BuildDuplicateKey(string importType, IReadOnlyDictionary<string, string> fields)
    {
        var employeeCode = GetCellValue(fields, "EmpCode");
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            return string.Empty;
        }

        return importType switch
        {
            var type when string.Equals(type, ImportTypes.LeaveBalance, StringComparison.OrdinalIgnoreCase) =>
                $"{employeeCode}|{GetCellValue(fields, "LEAVE_TYPE")}",
            var type when string.Equals(type, ImportTypes.LeaveEntry, StringComparison.OrdinalIgnoreCase) =>
                $"{employeeCode}|{GetCellValue(fields, "LEAVE_TYPE")}|{GetCellValue(fields, "FromDate")}|{GetCellValue(fields, "ToDate")}",
            var type when string.Equals(type, ImportTypes.ReimbursementEligibility, StringComparison.OrdinalIgnoreCase) =>
                $"{employeeCode}|{GetCellValue(fields, "ReimbursementType")}",
            var type when string.Equals(type, ImportTypes.ReimbursementClaim, StringComparison.OrdinalIgnoreCase) =>
                $"{employeeCode}|{GetCellValue(fields, "ReimbursementType")}",
            _ => $"{employeeCode}|{GetCellValue(fields, "ReimbursementType")}"
        };
    }

    private static void ResolveLookupIds(Dictionary<string, string> fields, IReadOnlyDictionary<string, int> leaveTypeMap, IReadOnlyDictionary<string, int> reimbursementTypeMap)
    {
        var leaveType = GetCellValue(fields, "LEAVE_TYPE");
        if (!string.IsNullOrWhiteSpace(leaveType) && leaveTypeMap.TryGetValue(leaveType, out var leaveTypeId))
        {
            fields["LeaveTypeId"] = leaveTypeId.ToString(CultureInfo.InvariantCulture);
        }

        var reimbursementType = GetCellValue(fields, "ReimbursementType");
        if (!string.IsNullOrWhiteSpace(reimbursementType) && reimbursementTypeMap.TryGetValue(reimbursementType, out var reimbursementTypeId))
        {
            fields["ReimbursementTypeId"] = reimbursementTypeId.ToString(CultureInfo.InvariantCulture);
        }
    }

    private static void ValidateLeaveType(IReadOnlyDictionary<string, string> fields, IReadOnlyDictionary<string, int> leaveTypeMap, List<string> errors)
    {
        var leaveType = GetCellValue(fields, "LEAVE_TYPE");
        if (string.IsNullOrWhiteSpace(leaveType))
        {
            errors.Add("LEAVE_TYPE is required.");
            return;
        }

        if (!leaveTypeMap.ContainsKey(leaveType))
        {
            errors.Add($"Leave type '{leaveType}' was not found.");
        }
    }

    private static void ValidateReimbursementType(IReadOnlyDictionary<string, string> fields, IReadOnlyDictionary<string, int> reimbursementTypeMap, List<string> errors)
    {
        var reimbursementType = GetCellValue(fields, "ReimbursementType");
        if (string.IsNullOrWhiteSpace(reimbursementType))
        {
            errors.Add("ReimbursementType is required.");
            return;
        }

        if (!reimbursementTypeMap.ContainsKey(reimbursementType))
        {
            errors.Add($"Reimbursement type '{reimbursementType}' was not found.");
        }
    }

    private static void ValidateDecimal(IReadOnlyDictionary<string, string> fields, string key, List<string> errors, bool required = true)
    {
        var value = GetCellValue(fields, key);
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                errors.Add($"{key} is required.");
            }

            return;
        }

        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            errors.Add($"{key} should be numeric.");
        }
    }

    private static void ValidateDate(IReadOnlyDictionary<string, string> fields, string key, List<string> errors, bool required = true)
    {
        var value = GetCellValue(fields, key);
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                errors.Add($"{key} is required.");
            }

            return;
        }

        if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            errors.Add($"{key} is not a valid date.");
        }
    }

    private static string GetCellString(Dictionary<string, object?> row, string header)
    {
        return row.TryGetValue(header, out var value)
            ? Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
            : string.Empty;
    }

    private static string GetCellValue(IReadOnlyDictionary<string, string> fields, string key)
    {
        return fields.TryGetValue(key, out var value) ? value.Trim() : string.Empty;
    }

    private static bool IsLeaveWorkflow(string importType)
    {
        return string.Equals(importType, ImportTypes.LeaveBalance, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ImportTypes.LeaveEntry, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsReimbursementWorkflow(string importType)
    {
        return string.Equals(importType, ImportTypes.ReimbursementEligibility, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ImportTypes.ReimbursementClaim, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ImportTypes.PreviousYearBalance, StringComparison.OrdinalIgnoreCase);
    }

    private static void UpdateSessionMetrics(ImportSession session, IReadOnlyList<LeaveReimbursementImportStageRow> rows)
    {
        session.TotalRows = rows.Count;
        session.ValidRows = rows.Count(IsValidRow);
        session.InvalidRows = rows.Count(row => !IsValidRow(row));
        session.HasDuplicates = rows.Any(row => row.IsDuplicate);
    }

    private static LeaveReimbursementImportStageRecord MapRecord(LeaveReimbursementImportStageRow row)
    {
        return new LeaveReimbursementImportStageRecord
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

    private static LeaveReimbursementImportStageRow MapStageRow(LeaveReimbursementImportStageRecord row)
    {
        return new LeaveReimbursementImportStageRow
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

    private static LeaveReimbursementImportReviewRowDto MapReviewRow(LeaveReimbursementImportStageRecord row)
    {
        return new LeaveReimbursementImportReviewRowDto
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
            throw new AppException("Only .xlsx workbooks are supported for leave and reimbursement imports.");
        }
    }

    private static void EnsureWorkflowSession(ImportSession session)
    {
        if (!ImportTypes.IsLeaveReimbursementImportType(session.ImportType))
        {
            throw new AppException("This session is not a leave or reimbursement import session.");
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
