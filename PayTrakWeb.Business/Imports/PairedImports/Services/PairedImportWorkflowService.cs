using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Imports.PairedImports.Abstractions;
using PayTrakWeb.Business.Imports.PairedImports.Dtos;
using PayTrakWeb.Business.Imports.PairedImports.Models;
using PayTrakWeb.Business.Transactions.Declarations.Contracts;
using PayTrakWeb.Business.Transactions.Tax.Contracts;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.PairedImports.Services;

public sealed class PairedImportWorkflowService : IPairedImportWorkflowService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IImportDefinitionRegistry _definitionRegistry;
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportWorkflowGuard _workflowGuard;
    private readonly IImportAuditRepository _auditRepository;
    private readonly IPairedImportStageRepository _stageRepository;
    private readonly ITaxWorkspaceService _taxWorkspaceService;
    private readonly IDeclarationEntryService _declarationEntryService;
    private readonly IEnumerable<IPairedImportCommitStrategy> _commitStrategies;
    private readonly ImportProcessingOptions _processingOptions;

    public PairedImportWorkflowService(
        IImportDefinitionRegistry definitionRegistry,
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportWorkflowGuard workflowGuard,
        IImportAuditRepository auditRepository,
        IPairedImportStageRepository stageRepository,
        ITaxWorkspaceService taxWorkspaceService,
        IDeclarationEntryService declarationEntryService,
        IEnumerable<IPairedImportCommitStrategy> commitStrategies,
        IOptions<ImportProcessingOptions> processingOptions)
    {
        _definitionRegistry = definitionRegistry;
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _workflowGuard = workflowGuard;
        _auditRepository = auditRepository;
        _stageRepository = stageRepository;
        _taxWorkspaceService = taxWorkspaceService;
        _declarationEntryService = declarationEntryService;
        _commitStrategies = commitStrategies;
        _processingOptions = processingOptions.Value;
    }

    public async Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!ImportTypes.IsPairedDeclarationImportType(request.ImportType))
        {
            throw new AppException("Use a valid paired import type: TaxDeclaration, TaxProof, RentDeclaration, or RentProof.");
        }

        if (!request.PayGroupId.HasValue || !request.WageDateFrom.HasValue || !request.WageDateTo.HasValue)
        {
            throw new AppException("Pay group and financial year range are required for paired imports.");
        }

        var changeMode = ResolveChangeMode(request.ImportType, request.ChangeMode);

        var session = await _orchestrationService.CreateSessionAsync(
            new ImportExecutionContext
            {
                WorkflowName = request.ImportType,
                WorkflowFamily = WorkflowFamily.TaxImport,
                ChangeMode = changeMode,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace
            },
            request.UploadedBy,
            request.PayGroupId,
            request.WageDateFrom,
            request.WageDateTo,
            cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "CreateSession", $"Paired import session created for workflow {request.ImportType}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        EnsureValidUpload(file);
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsurePairedImportSession(session);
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
        EnsurePairedImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Validate");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.SchemaValidated);

        var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var rows = await BuildStageRowsAsync(session, workbook, cancellationToken).ConfigureAwait(false);
        UpdateSessionMetrics(session, rows);
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.SchemaValidated, cancellationToken).ConfigureAwait(false);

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
        EnsurePairedImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Stage");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Staged);
        var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var rows = await BuildStageRowsAsync(session, workbook, cancellationToken).ConfigureAwait(false);
        await _stageRepository.ClearAsync(sessionId, cancellationToken).ConfigureAwait(false);
        await _stageRepository.BulkInsertAsync(sessionId, rows.Select(MapRecord).ToList(), cancellationToken).ConfigureAwait(false);
        UpdateSessionMetrics(session, rows);
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Staged, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Stage", $"Paired import staged with {rows.Count} rows.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<PairedImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsurePairedImportSession(session);
        var rows = await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return new PairedImportReviewResult
        {
            Session = session,
            Rows = rows.Select(MapReviewRow).ToList()
        };
    }

    public async Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsurePairedImportSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Commit");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Committed);
        var rows = (await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false)).Select(MapStageRow).ToList();
        if (rows.Count == 0)
        {
            throw new AppException("There are no staged paired import rows to commit.");
        }
        if (rows.Any(row => !IsValidRow(row)))
        {
            throw new AppException("Fix validation errors before committing this import session.");
        }

        var strategy = _commitStrategies.FirstOrDefault(item => string.Equals(item.ImportType, session.ImportType, StringComparison.OrdinalIgnoreCase))
                       ?? throw new AppException($"No paired import commit strategy registered for workflow '{session.ImportType}'.");
        var committed = await strategy.CommitAsync(session, rows, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Committed, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Commit", $"Paired import committed successfully. Rows={committed}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    internal static bool IsValidRow(PairedImportStageRow row) => string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase);

    private async Task<ImportWorkbookResult> ReadWorkbookAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<PairedImportStageRow>> BuildStageRowsAsync(ImportSession session, ImportWorkbookResult workbook, CancellationToken cancellationToken)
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

        var duplicateMap = workbook.Rows
            .Select((row, index) => new { Index = index + 1, EmployeeCode = GetCellString(row, "EmpCode") })
            .Where(item => !string.IsNullOrWhiteSpace(item.EmployeeCode))
            .GroupBy(item => item.EmployeeCode, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Index).ToHashSet(), StringComparer.OrdinalIgnoreCase);

        List<string>? taxColumns = null;
        if (IsTaxImport(session.ImportType))
        {
            var current = await _taxWorkspaceService.GetTaxEntryAsync(session.PayGroupId ?? 0, workbook.Rows.FirstOrDefault() is { } first ? GetCellString(first, "EmpCode") : string.Empty, session.WageDateFrom?.Year ?? 0, cancellationToken).ConfigureAwait(false);
            taxColumns = current.Components.Select(item => item.ColumnKey).ToList();
        }

        var unsupported = ResolveUnsupportedHeaders(session.ImportType, headers, taxColumns);
        if (unsupported.Count > 0)
        {
            throw new AppException($"Unsupported paired import headers found: {string.Join(", ", unsupported)}.");
        }

        var rows = new List<PairedImportStageRow>();
        for (var i = 0; i < workbook.Rows.Count; i++)
        {
            var fields = headers.ToDictionary(header => header, header => GetCellString(workbook.Rows[i], header), StringComparer.OrdinalIgnoreCase);
            var employeeCode = fields.GetValueOrDefault("EmpCode", string.Empty);
            var errors = await ValidateRowAsync(session, fields, taxColumns, cancellationToken).ConfigureAwait(false);
            var isDuplicate = !string.IsNullOrWhiteSpace(employeeCode)
                              && duplicateMap.TryGetValue(employeeCode, out var rowNumbers)
                              && rowNumbers.Count > 1;
            if (isDuplicate)
            {
                errors.Add("Duplicate employee code in workbook.");
            }

            rows.Add(new PairedImportStageRow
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

        return rows;
    }

    private async Task<List<string>> ValidateRowAsync(ImportSession session, Dictionary<string, string> fields, IReadOnlyList<string>? taxColumns, CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var employeeCode = fields.GetValueOrDefault("EmpCode", string.Empty);
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            errors.Add("Employee code is required.");
            return errors;
        }

        var payGroupId = session.PayGroupId ?? 0;
        var year = session.WageDateFrom?.Year ?? 0;
        if (IsTaxImport(session.ImportType))
        {
            try
            {
                await _taxWorkspaceService.ValidateEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
            }
            catch (AppException ex)
            {
                errors.Add(ex.Message);
            }

            if (string.IsNullOrWhiteSpace(fields.GetValueOrDefault("TDSLocation", string.Empty)))
            {
                errors.Add("TDS location is required.");
            }

            foreach (var header in fields.Keys.Where(key => !string.Equals(key, "EmpCode", StringComparison.OrdinalIgnoreCase) && !string.Equals(key, "TDSLocation", StringComparison.OrdinalIgnoreCase)))
            {
                if (taxColumns is not null && !taxColumns.Contains(header, StringComparer.OrdinalIgnoreCase))
                {
                    errors.Add($"Unsupported tax component '{header}'.");
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(fields[header]) && (!decimal.TryParse(fields[header], NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount < 0))
                {
                    errors.Add($"Component '{header}' must be a non-negative number.");
                }
            }
        }
        else
        {
            try
            {
                await _declarationEntryService.ValidateEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
            }
            catch (AppException ex)
            {
                errors.Add(ex.Message);
            }

            foreach (var month in PairedImportFieldSets.RentMonthHeaders)
            {
                var value = fields.GetValueOrDefault(month, string.Empty);
                if (!string.IsNullOrWhiteSpace(value) && (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount < 0))
                {
                    errors.Add($"{month} must be a non-negative number.");
                }
            }
        }

        if (year < 2000 || year > 2100)
        {
            errors.Add("Financial year is invalid.");
        }

        return errors;
    }

    private static ChangeMode ResolveChangeMode(string importType, ChangeMode requestedMode)
    {
        return importType switch
        {
            var type when string.Equals(type, ImportTypes.TaxDeclaration, StringComparison.OrdinalIgnoreCase) => ChangeMode.Edit,
            var type when string.Equals(type, ImportTypes.TaxProof, StringComparison.OrdinalIgnoreCase) => ChangeMode.Edit,
            var type when string.Equals(type, ImportTypes.RentDeclaration, StringComparison.OrdinalIgnoreCase) => ChangeMode.Edit,
            var type when string.Equals(type, ImportTypes.RentProof, StringComparison.OrdinalIgnoreCase) => ChangeMode.Edit,
            _ => requestedMode
        };
    }

    private static List<string> ResolveUnsupportedHeaders(string importType, IReadOnlyCollection<string> headers, IReadOnlyCollection<string>? taxColumns)
    {
        if (IsTaxImport(importType))
        {
            return headers
                .Where(header => !PairedImportFieldSets.TaxBaseHeaders.Contains(header)
                                 && (taxColumns is null || !taxColumns.Contains(header, StringComparer.OrdinalIgnoreCase)))
                .ToList();
        }

        return headers
            .Where(header => !PairedImportFieldSets.RentSupportedHeaders.Contains(header))
            .ToList();
    }

    private static bool IsTaxImport(string importType) => string.Equals(importType, ImportTypes.TaxDeclaration, StringComparison.OrdinalIgnoreCase) || string.Equals(importType, ImportTypes.TaxProof, StringComparison.OrdinalIgnoreCase);

    private static string GetCellString(Dictionary<string, object?> row, string header)
    {
        return row.TryGetValue(header, out var value)
            ? Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
            : string.Empty;
    }

    private static void UpdateSessionMetrics(ImportSession session, IReadOnlyList<PairedImportStageRow> rows)
    {
        session.TotalRows = rows.Count;
        session.ValidRows = rows.Count(IsValidRow);
        session.InvalidRows = rows.Count(row => !IsValidRow(row));
        session.HasDuplicates = rows.Any(row => row.IsDuplicate);
    }

    private static PairedImportStageRecord MapRecord(PairedImportStageRow row) => new()
    {
        SessionId = row.SessionId,
        RowNumber = row.RowNumber,
        EmployeeCode = row.EmployeeCode,
        ValidationStatus = row.ValidationStatus,
        ValidationMessage = row.ValidationMessage,
        IsDuplicate = row.IsDuplicate,
        PayloadJson = JsonSerializer.Serialize(row.Fields, JsonOptions)
    };

    private static PairedImportStageRow MapStageRow(PairedImportStageRecord row) => new()
    {
        SessionId = row.SessionId,
        RowNumber = row.RowNumber,
        EmployeeCode = row.EmployeeCode,
        ValidationStatus = row.ValidationStatus,
        ValidationMessage = row.ValidationMessage,
        IsDuplicate = row.IsDuplicate,
        Fields = JsonSerializer.Deserialize<Dictionary<string, string>>(row.PayloadJson, JsonOptions) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    };

    private static PairedImportReviewRowDto MapReviewRow(PairedImportStageRecord row) => new()
    {
        RowNumber = row.RowNumber,
        EmployeeCode = row.EmployeeCode,
        ValidationStatus = row.ValidationStatus,
        ValidationMessage = row.ValidationMessage,
        IsDuplicate = row.IsDuplicate,
        Fields = JsonSerializer.Deserialize<Dictionary<string, string>>(row.PayloadJson, JsonOptions) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    };

    private static ImportSessionDto MapSession(ImportSession session) => new()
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
            throw new AppException("Only .xlsx workbooks are supported for paired imports.");
        }
    }

    private static void EnsurePairedImportSession(ImportSession session)
    {
        if (!ImportTypes.IsPairedDeclarationImportType(session.ImportType))
        {
            throw new AppException("This session is not a paired import session.");
        }
    }

    private async Task WriteAuditAsync(ImportSession session, string actionName, string details, CancellationToken cancellationToken)
    {
        await _auditRepository.WriteAsync(new ImportAuditEntry
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            WorkflowState = (int)session.WorkflowState,
            ActionName = actionName,
            ActionBy = session.UploadedBy,
            ActionOn = DateTime.UtcNow,
            Details = details
        }, cancellationToken).ConfigureAwait(false);
    }
}
