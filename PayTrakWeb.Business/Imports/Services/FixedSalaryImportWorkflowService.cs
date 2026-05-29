using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class FixedSalaryImportWorkflowService : IFixedSalaryImportWorkflowService
{
    private readonly IImportDefinitionRegistry _definitionRegistry;
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportSchemaValidator _schemaValidator;
    private readonly IImportValidationPipeline _validationPipeline;
    private readonly IImportStagingService _stagingService;
    private readonly IFixedSalaryImportMetadataService _metadataService;
    private readonly IImportWorkflowGuard _workflowGuard;
    private readonly IEnumerable<IImportCommitStrategy> _commitStrategies;
    private readonly IImportAuditRepository _auditRepository;
    private readonly ImportProcessingOptions _processingOptions;
    private readonly ILogger<FixedSalaryImportWorkflowService> _logger;

    public FixedSalaryImportWorkflowService(
        IImportDefinitionRegistry definitionRegistry,
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportSchemaValidator schemaValidator,
        IImportValidationPipeline validationPipeline,
        IImportStagingService stagingService,
        IFixedSalaryImportMetadataService metadataService,
        IImportWorkflowGuard workflowGuard,
        IEnumerable<IImportCommitStrategy> commitStrategies,
        IImportAuditRepository auditRepository,
        IOptions<ImportProcessingOptions> processingOptions,
        ILogger<FixedSalaryImportWorkflowService> logger)
    {
        _definitionRegistry = definitionRegistry;
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _schemaValidator = schemaValidator;
        _validationPipeline = validationPipeline;
        _stagingService = stagingService;
        _metadataService = metadataService;
        _workflowGuard = workflowGuard;
        _commitStrategies = commitStrategies;
        _auditRepository = auditRepository;
        _processingOptions = processingOptions.Value;
        _logger = logger;
    }

    public async Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!string.Equals(request.ImportType, ImportTypes.FixedSalary, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("This workflow currently supports only Fixed Salary import.");
        }

        var session = await _orchestrationService.CreateSessionAsync(
            new ImportExecutionContext
            {
                WorkflowName = request.ImportType,
                WorkflowFamily = request.WorkflowFamily,
                ChangeMode = request.ChangeMode,
                WorkspaceHostType = request.WorkspaceHostType
            },
            request.UploadedBy,
            request.PayGroupId,
            request.WageDateFrom,
            request.WageDateTo,
            cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "CreateSession", $"Import session created for pay group {request.PayGroupId}.", cancellationToken).ConfigureAwait(false);

        return MapSession(session);
    }

    public async Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new AppException("Select an Excel workbook to upload.");
        }

        if (file.Length > _processingOptions.MaxUploadFileBytes)
        {
            throw new AppException($"The uploaded workbook exceeds the maximum supported file size of {_processingOptions.MaxUploadFileBytes} bytes.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("Only .xlsx workbooks are supported for import.");
        }

        var allowedContentTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "application/octet-stream"
        };

        if (!string.IsNullOrWhiteSpace(file.ContentType) && !allowedContentTypes.Contains(file.ContentType))
        {
            throw new AppException("The uploaded file does not appear to be a supported Excel workbook.");
        }

        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        _workflowGuard.EnsureOperationAllowed(session, "Upload");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Uploaded);
        var filePath = await _fileStorageService.SaveAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
        session.FileName = file.FileName;
        session.StoredFileName = file.FileName;
        session.StoredFilePath = filePath;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Uploaded, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Upload", $"Workbook '{file.FileName}' uploaded ({file.Length} bytes).", cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Import upload completed SessionId={SessionId} ImportType={ImportType} FileName={FileName} FileSizeBytes={FileSizeBytes} WorkflowState={WorkflowState}", sessionId, session.ImportType, file.FileName, file.Length, session.WorkflowState);
        return MapSession(session);
    }

    public async Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var operation = new ImportOperationContext
        {
            SessionId = sessionId,
            ImportType = ImportTypes.FixedSalary,
            WorkflowStep = "Validate"
        };

        try
        {
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            _workflowGuard.EnsureOperationAllowed(session, "Validate");
            _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.SchemaValidated);
            var definition = _definitionRegistry.Get(ImportTypes.FixedSalary);
            var components = await _metadataService.GetImportableComponentsAsync(session.PayGroupId ?? 0, cancellationToken).ConfigureAwait(false);
            var employeeCodes = await _metadataService.GetEmployeeCodesAsync(session.PayGroupId ?? 0, cancellationToken).ConfigureAwait(false);
            operation.FileSizeBytes = await _fileStorageService.GetFileSizeAsync(sessionId, cancellationToken).ConfigureAwait(false) ?? 0;
            var parseStopwatch = Stopwatch.StartNew();
            var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
            parseStopwatch.Stop();
            operation.ParseDurationMs = parseStopwatch.ElapsedMilliseconds;
            operation.ParsedRowCount = workbook.Rows.Count;
            var allowedHeaders = BuildAllowedHeaders(definition, components);

            var validationStopwatch = Stopwatch.StartNew();
            var schemaResult = await _schemaValidator.ValidateAsync(definition, workbook, allowedHeaders, cancellationToken).ConfigureAwait(false);
            var pipelineResult = await _validationPipeline.ValidateAsync(
                new ImportValidationContext
                {
                    Session = session,
                    Definition = definition,
                    Workbook = workbook,
                    AllowedHeaders = allowedHeaders,
                    EmployeeCodes = employeeCodes,
                    ComponentCodes = components.Select(component => component.ComponentCode).ToList()
                },
                cancellationToken).ConfigureAwait(false);
            validationStopwatch.Stop();

            var aggregate = MergeValidationResults(schemaResult, pipelineResult, workbook.Rows.Count);
            session.TotalRows = aggregate.TotalRows;
            session.ValidRows = aggregate.ValidRows;
            session.InvalidRows = aggregate.InvalidRows;
            session.HasDuplicates = aggregate.DuplicateRows > 0;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.SchemaValidated, cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(session, "Validate", $"Validation completed. ParsedRows={aggregate.TotalRows}, InvalidRows={aggregate.InvalidRows}, DuplicateRows={aggregate.DuplicateRows}.", cancellationToken).ConfigureAwait(false);

            operation.Success = aggregate.IsValid;
            operation.TotalRows = aggregate.TotalRows;
            operation.ParsedRowCount = aggregate.TotalRows;
            operation.ValidRows = aggregate.ValidRows;
            operation.ValidatedRowCount = aggregate.ValidRows;
            operation.InvalidRows = aggregate.InvalidRows;
            operation.DuplicateRows = aggregate.DuplicateRows;
            operation.DuplicateRowCount = aggregate.DuplicateRows;
            operation.ValidationDurationMs = validationStopwatch.ElapsedMilliseconds;
            operation.DurationMs = (long)(DateTime.UtcNow - operation.StartedOn).TotalMilliseconds;
            _logger.LogInformation("Import validation completed SessionId={SessionId} FileSizeBytes={FileSizeBytes} ParsedRowCount={ParsedRowCount} ValidRows={ValidRows} InvalidRows={InvalidRows} DuplicateRows={DuplicateRows} ParseDurationMs={ParseDurationMs} ValidationDurationMs={ValidationDurationMs} WorkflowState={WorkflowState}", sessionId, operation.FileSizeBytes, operation.ParsedRowCount, operation.ValidRows, operation.InvalidRows, operation.DuplicateRows, operation.ParseDurationMs, operation.ValidationDurationMs, session.WorkflowState);

            return aggregate;
        }
        catch (Exception ex)
        {
            operation.Success = false;
            operation.FailureReason = ex.Message;
            operation.DurationMs = (long)(DateTime.UtcNow - operation.StartedOn).TotalMilliseconds;
            _logger.LogError(ex, "Import validation failed SessionId={SessionId}", sessionId);
            await MarkFailureAsync(sessionId, "Validate", ex, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    public async Task<ImportSessionDto> StageAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var operation = new ImportOperationContext
        {
            SessionId = sessionId,
            ImportType = ImportTypes.FixedSalary,
            WorkflowStep = "Stage"
        };

        try
        {
            var stageStopwatch = Stopwatch.StartNew();
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            _workflowGuard.EnsureOperationAllowed(session, "Stage");
            _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Staged);
            var definition = _definitionRegistry.Get(ImportTypes.FixedSalary);
            var components = await _metadataService.GetImportableComponentsAsync(session.PayGroupId ?? 0, cancellationToken).ConfigureAwait(false);
            var employeeCodes = await _metadataService.GetEmployeeCodesAsync(session.PayGroupId ?? 0, cancellationToken).ConfigureAwait(false);
            operation.FileSizeBytes = await _fileStorageService.GetFileSizeAsync(sessionId, cancellationToken).ConfigureAwait(false) ?? 0;
            var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);

            var stageRows = BuildStageRows(session, definition, workbook, components, employeeCodes);
            await _stagingService.StageAsync(sessionId, stageRows, cancellationToken).ConfigureAwait(false);

            session.TotalRows = stageRows.Select(row => row.RowNumber).Distinct().Count();
            session.ValidRows = stageRows.Count(row => string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase));
            session.InvalidRows = stageRows.Count(row => !string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase));
            session.HasDuplicates = stageRows.Any(row => row.ValidationMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase));
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Staged, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(
                sessionId,
                session.InvalidRows == 0 && !session.HasDuplicates ? ImportWorkflowState.ReadyForCommit : ImportWorkflowState.AwaitingReview,
                cancellationToken).ConfigureAwait(false);

            stageStopwatch.Stop();
            operation.Success = true;
            operation.StageDurationMs = stageStopwatch.ElapsedMilliseconds;
            operation.TotalRows = session.TotalRows;
            operation.ValidRows = session.ValidRows;
            operation.InvalidRows = session.InvalidRows;
            operation.DuplicateRows = session.HasDuplicates ? 1 : 0;
            operation.DurationMs = (long)(DateTime.UtcNow - operation.StartedOn).TotalMilliseconds;
            await WriteAuditAsync(session, "Stage", $"Stage rows created={stageRows.Count}, ReviewState={session.WorkflowState}.", cancellationToken).ConfigureAwait(false);
            _logger.LogInformation("Import staging completed SessionId={SessionId} FileSizeBytes={FileSizeBytes} StageRowCount={StageRowCount} EmployeeRowCount={EmployeeRowCount} InvalidRows={InvalidRows} DurationMs={DurationMs} WorkflowState={WorkflowState}", sessionId, operation.FileSizeBytes, stageRows.Count, session.TotalRows, session.InvalidRows, operation.StageDurationMs, session.WorkflowState);
            return MapSession(session);
        }
        catch (Exception ex)
        {
            operation.Success = false;
            operation.FailureReason = ex.Message;
            operation.DurationMs = (long)(DateTime.UtcNow - operation.StartedOn).TotalMilliseconds;
            _logger.LogError(ex, "Import staging failed SessionId={SessionId}", sessionId);
            await MarkFailureAsync(sessionId, "Stage", ex, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    public async Task<ImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var reviewStopwatch = Stopwatch.StartNew();
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var rows = await _stagingService.GetRowsAsync(sessionId, cancellationToken).ConfigureAwait(false);
        reviewStopwatch.Stop();
        _logger.LogInformation("Import review loaded SessionId={SessionId} StageRowCount={StageRowCount} DurationMs={DurationMs} WorkflowState={WorkflowState}", sessionId, rows.Count, reviewStopwatch.ElapsedMilliseconds, session.WorkflowState);
        return new ImportReviewResult
        {
            Session = session,
            Rows = rows.Select(row => new ImportReviewRowDto
            {
                RowNumber = row.RowNumber,
                EmployeeCode = row.EmployeeCode,
                ComponentCode = row.ComponentCode,
                Amount = row.Amount,
                ValidationStatus = row.ValidationStatus,
                ValidationMessage = row.ValidationMessage,
                IsDuplicate = row.ValidationMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase)
            }).ToList()
        };
    }

    public async Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var operation = new ImportOperationContext
        {
            SessionId = sessionId,
            ImportType = ImportTypes.FixedSalary,
            WorkflowStep = "Commit"
        };

        try
        {
            var commitStopwatch = Stopwatch.StartNew();
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            _workflowGuard.EnsureOperationAllowed(session, "Commit");
            _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Committed);
            session.ProcessingNode = Environment.MachineName;
            session.ProcessingStartedOn = DateTime.UtcNow;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);

            var strategy = _commitStrategies.Single(item => string.Equals(item.ImportType, ImportTypes.FixedSalary, StringComparison.OrdinalIgnoreCase));
            var committedRows = await strategy.CommitAsync(session, cancellationToken).ConfigureAwait(false);
            session.ProcessingNode = null;
            session.ProcessingStartedOn = null;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Committed, cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(session, "Commit", $"Committed {committedRows} employee rows.", cancellationToken).ConfigureAwait(false);

            commitStopwatch.Stop();
            operation.Success = true;
            operation.CommittedRowCount = committedRows;
            operation.CommitDurationMs = commitStopwatch.ElapsedMilliseconds;
            operation.DurationMs = (long)(DateTime.UtcNow - operation.StartedOn).TotalMilliseconds;
            _logger.LogInformation("Import commit completed SessionId={SessionId} CommittedRowCount={CommittedRowCount} CommitDurationMs={CommitDurationMs} WorkflowState={WorkflowState}", sessionId, operation.CommittedRowCount, operation.CommitDurationMs, session.WorkflowState);
            return MapSession(session);
        }
        catch (Exception ex)
        {
            operation.Success = false;
            operation.FailureReason = ex.Message;
            operation.DurationMs = (long)(DateTime.UtcNow - operation.StartedOn).TotalMilliseconds;
            _logger.LogError(ex, "Import commit failed SessionId={SessionId}", sessionId);
            await ClearProcessingAsync(sessionId, cancellationToken).ConfigureAwait(false);
            await MarkFailureAsync(sessionId, "Commit", ex, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private async Task<ImportWorkbookResult> ReadWorkbookAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyCollection<string> BuildAllowedHeaders(ImportDefinition definition, IReadOnlyList<FixedSalaryImportComponent> components)
    {
        return definition.RequiredHeaders
            .Concat(components.Select(component => component.ComponentCode))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static ImportValidationResponseDto MergeValidationResults(ImportValidationResult schemaResult, ImportValidationResult pipelineResult, int totalRows)
    {
        var errors = schemaResult.Errors.Concat(pipelineResult.Errors).Distinct().ToList();
        var invalidRows = schemaResult.InvalidRowCount + pipelineResult.InvalidRowCount;
        var duplicateRows = schemaResult.DuplicateRowCount + pipelineResult.DuplicateRowCount;
        return new ImportValidationResponseDto
        {
            IsValid = schemaResult.IsValid && pipelineResult.IsValid,
            TotalRows = totalRows,
            ValidRows = Math.Max(totalRows - invalidRows, 0),
            InvalidRows = invalidRows,
            DuplicateRows = duplicateRows,
            Errors = errors
        };
    }

    private static List<ImportStageRow> BuildStageRows(
        ImportSession session,
        ImportDefinition definition,
        ImportWorkbookResult workbook,
        IReadOnlyList<FixedSalaryImportComponent> components,
        IReadOnlySet<string> employeeCodes)
    {
        var componentLookup = components.ToDictionary(item => item.ComponentCode, item => item, StringComparer.OrdinalIgnoreCase);
        var duplicateEmployees = workbook.Rows
            .Select(row => row.TryGetValue("EmpCode", out var value) ? Convert.ToString(value)?.Trim() ?? string.Empty : string.Empty)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .GroupBy(value => value, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var rows = new List<ImportStageRow>();
        for (var index = 0; index < workbook.Rows.Count; index++)
        {
            var row = workbook.Rows[index];
            var rowNumber = index + 2;
            var employeeCode = row.TryGetValue("EmpCode", out var employeeValue)
                ? Convert.ToString(employeeValue, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty
                : string.Empty;

            foreach (var component in components)
            {
                row.TryGetValue(component.ComponentCode, out var rawValue);
                var textValue = Convert.ToString(rawValue, CultureInfo.InvariantCulture)?.Trim();
                if (string.IsNullOrWhiteSpace(textValue))
                {
                    continue;
                }

                var stageRow = new ImportStageRow
                {
                    SessionId = session.SessionId,
                    RowNumber = rowNumber,
                    EmployeeCode = employeeCode,
                    ComponentCode = component.ComponentCode,
                    ValidationStatus = "Valid"
                };

                var messages = new List<string>();
                if (string.IsNullOrWhiteSpace(employeeCode))
                {
                    messages.Add("Employee code is required.");
                }
                else if (!employeeCodes.Contains(employeeCode))
                {
                    messages.Add("Employee code is not part of the selected pay group.");
                }

                if (duplicateEmployees.Contains(employeeCode))
                {
                    messages.Add("Duplicate employee code found in workbook.");
                }

                if (!componentLookup.ContainsKey(component.ComponentCode))
                {
                    messages.Add("Component is not valid for this pay group.");
                }

                if (decimal.TryParse(textValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount))
                {
                    stageRow.Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    messages.Add("Amount is not numeric.");
                }

                if (messages.Count > 0)
                {
                    stageRow.ValidationStatus = "Invalid";
                    stageRow.ValidationMessage = string.Join(" ", messages);
                }
                else
                {
                    stageRow.ValidationMessage = "Ready for commit.";
                }

                rows.Add(stageRow);
            }
        }

        if (rows.Count == 0)
        {
            throw new AppException("The workbook does not contain any fixed salary values to stage.");
        }

        return rows;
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

    private async Task WriteAuditAsync(ImportSession session, string actionName, string details, CancellationToken cancellationToken)
    {
        await _auditRepository.WriteAsync(new ImportAuditEntry
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            WorkflowState = (int)session.WorkflowState,
            ActionName = actionName,
            ActionBy = session.UploadedBy,
            Details = details
        }, cancellationToken).ConfigureAwait(false);
    }

    private async Task ClearProcessingAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        session.ProcessingNode = null;
        session.ProcessingStartedOn = null;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task MarkFailureAsync(Guid sessionId, string actionName, Exception exception, CancellationToken cancellationToken)
    {
        try
        {
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            if (ShouldSkipFailureTracking(exception, session, actionName))
            {
                return;
            }

            var failure = new ImportOperationalError
            {
                SessionId = sessionId,
                FailureType = ClassifyFailure(exception, actionName),
                Message = exception.Message,
                IsRecoverable = actionName is "Validate" or "Stage" or "Commit"
            };

            var nextState = failure.IsRecoverable ? ImportWorkflowState.RecoverableFailure : ImportWorkflowState.Failed;
            if (session.WorkflowState != nextState)
            {
                if (CanTransitionToFailureState(session.WorkflowState, nextState))
                {
                    session = await _orchestrationService.AdvanceStateAsync(sessionId, nextState, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    session.WorkflowState = nextState;
                    await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
                }
            }

            await WriteAuditAsync(session, actionName + "Failed", $"{failure.FailureType}: {failure.Message}", cancellationToken).ConfigureAwait(false);
        }
        catch (Exception failureTrackingException)
        {
            _logger.LogWarning(failureTrackingException, "Import failure bookkeeping could not be completed SessionId={SessionId} ActionName={ActionName}", sessionId, actionName);
        }
    }

    private static bool CanTransitionToFailureState(ImportWorkflowState currentState, ImportWorkflowState nextState)
    {
        return currentState switch
        {
            ImportWorkflowState.Uploaded => nextState is ImportWorkflowState.Failed or ImportWorkflowState.RecoverableFailure,
            ImportWorkflowState.SchemaValidated => nextState is ImportWorkflowState.Failed or ImportWorkflowState.RecoverableFailure,
            ImportWorkflowState.Staged => nextState is ImportWorkflowState.Failed or ImportWorkflowState.RecoverableFailure,
            ImportWorkflowState.AwaitingReview => nextState is ImportWorkflowState.Failed or ImportWorkflowState.RecoverableFailure,
            ImportWorkflowState.ReadyForCommit => nextState is ImportWorkflowState.Failed or ImportWorkflowState.RecoverableFailure,
            _ => false
        };
    }

    private static ImportFailureType ClassifyFailure(Exception exception, string actionName)
    {
        if (actionName == "Commit")
        {
            return ImportFailureType.Commit;
        }

        if (actionName == "Validate" && exception is AppException appException)
        {
            return appException.Message.Contains("parse", StringComparison.OrdinalIgnoreCase)
                ? ImportFailureType.Parsing
                : ImportFailureType.Validation;
        }

        if (actionName == "Upload")
        {
            return ImportFailureType.Infrastructure;
        }

        return exception is AppException ? ImportFailureType.Workflow : ImportFailureType.Infrastructure;
    }

    private static bool ShouldSkipFailureTracking(Exception exception, ImportSession session, string actionName)
    {
        if (exception is not AppException appException)
        {
            return false;
        }

        if (session.WorkflowState is ImportWorkflowState.Committed or ImportWorkflowState.Archived)
        {
            return true;
        }

        return appException.Message.Contains("Operation '", StringComparison.OrdinalIgnoreCase) ||
               appException.Message.Contains("Cannot transition import workflow", StringComparison.OrdinalIgnoreCase);
    }
}
