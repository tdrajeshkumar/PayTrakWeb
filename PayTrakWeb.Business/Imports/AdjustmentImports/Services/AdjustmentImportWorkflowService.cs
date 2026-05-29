using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports.Dtos;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentImportWorkflowService : IAdjustmentImportWorkflowService
{
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportSchemaValidator _schemaValidator;
    private readonly IImportValidationPipeline _validationPipeline;
    private readonly AdjustmentImportValidationContextFactory _validationContextFactory;
    private readonly IAdjustmentImportStagingService _stagingService;
    private readonly IAdjustmentImportStageRepository _stageRepository;
    private readonly IAdjustmentImportCommitStrategy _commitStrategy;
    private readonly IImportWorkflowGuard _workflowGuard;
    private readonly IImportSessionRecoveryService _recoveryService;
    private readonly IImportAuditRepository _auditRepository;
    private readonly ImportProcessingOptions _processingOptions;
    private readonly ILogger<AdjustmentImportWorkflowService> _logger;

    public AdjustmentImportWorkflowService(
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportSchemaValidator schemaValidator,
        IImportValidationPipeline validationPipeline,
        AdjustmentImportValidationContextFactory validationContextFactory,
        IAdjustmentImportStagingService stagingService,
        IAdjustmentImportStageRepository stageRepository,
        IAdjustmentImportCommitStrategy commitStrategy,
        IImportWorkflowGuard workflowGuard,
        IImportSessionRecoveryService recoveryService,
        IImportAuditRepository auditRepository,
        IOptions<ImportProcessingOptions> processingOptions,
        ILogger<AdjustmentImportWorkflowService> logger)
    {
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _schemaValidator = schemaValidator;
        _validationPipeline = validationPipeline;
        _validationContextFactory = validationContextFactory;
        _stagingService = stagingService;
        _stageRepository = stageRepository;
        _commitStrategy = commitStrategy;
        _workflowGuard = workflowGuard;
        _recoveryService = recoveryService;
        _auditRepository = auditRepository;
        _processingOptions = processingOptions.Value;
        _logger = logger;
    }

    public async Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!ImportTypes.IsAdjustmentImportType(request.ImportType) || string.Equals(request.ImportType, ImportTypes.SalaryAdjustment, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("Use a specific adjustment import type: AdjustmentEarning, AdjustmentDeduction, or AdjustmentOthers.");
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
        await WriteAuditAsync(session, "CreateSession", $"Adjustment import session created for pay group {request.PayGroupId}.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        EnsureValidUpload(file);

        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureAdjustmentSession(session);
        _workflowGuard.EnsureOperationAllowed(session, "Upload");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Uploaded);

        await WriteAuditAsync(session, "UploadStarted", $"Upload started for workbook '{file.FileName}'.", cancellationToken).ConfigureAwait(false);
        var filePath = await _fileStorageService.SaveAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
        session.FileName = file.FileName;
        session.StoredFileName = file.FileName;
        session.StoredFilePath = filePath;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Uploaded, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "UploadCompleted", $"Workbook '{file.FileName}' uploaded ({file.Length} bytes).", cancellationToken).ConfigureAwait(false);

        _logger.LogInformation(
            "Adjustment import upload completed SessionId={SessionId} ImportType={ImportType} FileName={FileName} FileSizeBytes={FileSizeBytes} WorkflowState={WorkflowState}",
            sessionId,
            session.ImportType,
            file.FileName,
            file.Length,
            session.WorkflowState);
        return MapSession(session);
    }

    public async Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var operation = new ImportOperationContext
        {
            SessionId = sessionId,
            WorkflowStep = "Validate"
        };

        try
        {
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            EnsureAdjustmentSession(session);
            operation.ImportType = session.ImportType;
            _workflowGuard.EnsureOperationAllowed(session, "Validate");
            _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.SchemaValidated);

            await WriteAuditAsync(session, "ValidationStarted", "Adjustment import validation started.", cancellationToken).ConfigureAwait(false);

            var workbook = await ReadWorkbookAsync(sessionId, cancellationToken).ConfigureAwait(false);
            var validationContext = await _validationContextFactory.BuildAsync(session, workbook, cancellationToken).ConfigureAwait(false);
            var schemaResult = await _schemaValidator.ValidateAsync(
                validationContext.Definition,
                workbook,
                validationContext.AllowedHeaders,
                cancellationToken).ConfigureAwait(false);
            var pipelineResult = await _validationPipeline.ValidateAsync(validationContext, cancellationToken).ConfigureAwait(false);

            var aggregate = MergeValidationResults(schemaResult, pipelineResult, workbook.Rows.Count);
            session.TotalRows = aggregate.TotalRows;
            session.ValidRows = aggregate.ValidRows;
            session.InvalidRows = aggregate.InvalidRows;
            session.HasDuplicates = aggregate.DuplicateRows > 0;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.SchemaValidated, cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(
                session,
                "ValidationCompleted",
                $"Validation completed. ParsedRows={aggregate.TotalRows}, InvalidRows={aggregate.InvalidRows}, DuplicateRows={aggregate.DuplicateRows}.",
                cancellationToken).ConfigureAwait(false);

            var stageResult = await _stagingService.StageAsync(sessionId, cancellationToken).ConfigureAwait(false);
            session.TotalRows = stageResult.TotalRows;
            session.ValidRows = stageResult.ValidRows;
            session.InvalidRows = stageResult.InvalidRows;
            session.HasDuplicates = aggregate.DuplicateRows > 0;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Staged, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(
                sessionId,
                session.InvalidRows == 0 && !session.HasDuplicates ? ImportWorkflowState.ReadyForCommit : ImportWorkflowState.AwaitingReview,
                cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(
                session,
                "StageCompleted",
                $"Adjustment rows staged. TotalRows={stageResult.TotalRows}, InvalidRows={stageResult.InvalidRows}, WorkflowState={session.WorkflowState}.",
                cancellationToken).ConfigureAwait(false);

            operation.Success = aggregate.IsValid;
            operation.TotalRows = aggregate.TotalRows;
            operation.ValidRows = aggregate.ValidRows;
            operation.InvalidRows = aggregate.InvalidRows;
            operation.DuplicateRows = aggregate.DuplicateRows;

            _logger.LogInformation(
                "Adjustment import validation completed SessionId={SessionId} TotalRows={TotalRows} ValidRows={ValidRows} InvalidRows={InvalidRows} DuplicateRows={DuplicateRows} WorkflowState={WorkflowState}",
                sessionId,
                aggregate.TotalRows,
                aggregate.ValidRows,
                aggregate.InvalidRows,
                aggregate.DuplicateRows,
                session.WorkflowState);

            return aggregate;
        }
        catch (Exception ex)
        {
            operation.Success = false;
            operation.FailureReason = ex.Message;
            _logger.LogError(ex, "Adjustment import validation failed SessionId={SessionId}", sessionId);
            await MarkFailureAsync(sessionId, "Validate", ex, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    public async Task<PagedImportReviewResult<AdjustmentImportReviewRowDto>> ReviewAsync(
        AdjustmentImportReviewRequest request,
        CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(request.SessionId, cancellationToken).ConfigureAwait(false);
        EnsureAdjustmentSession(session);

        await WriteAuditAsync(
            session,
            "ReviewRequested",
            $"Paged review requested. PageNumber={request.PageNumber}, PageSize={request.PageSize}.",
            cancellationToken).ConfigureAwait(false);

        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 100 : Math.Min(request.PageSize, _processingOptions.MaxImportRows);

        var (rows, totalRows) = await _stageRepository.GetPagedAsync(
                request.SessionId,
                pageNumber,
                pageSize,
                request.IsValid,
                request.ConflictRowsOnly,
                request.EmployeeCode,
                request.ComponentCode,
                request.ValidationErrorContains,
                request.SortBy,
                request.SortDescending,
                cancellationToken)
            .ConfigureAwait(false);

        await WriteAuditAsync(
            session,
            "ReviewGenerated",
            $"Paged review generated. PageNumber={pageNumber}, PageSize={pageSize}, TotalRows={totalRows}.",
            cancellationToken).ConfigureAwait(false);

        return new PagedImportReviewResult<AdjustmentImportReviewRowDto>
        {
            Rows = rows.Select(MapReviewRow).ToList(),
            TotalRows = totalRows,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalRows == 0 ? 0 : (int)Math.Ceiling(totalRows / (double)pageSize)
        };
    }

    public async Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            EnsureAdjustmentSession(session);
            _workflowGuard.EnsureOperationAllowed(session, "Commit");
            _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Committed);

            var context = BuildAdjustmentContext(session);
            session.ProcessingNode = Environment.MachineName;
            session.ProcessingStartedOn = DateTime.UtcNow;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);

            await WriteAuditAsync(session, "CommitStarted", "Adjustment import commit started.", cancellationToken).ConfigureAwait(false);
            var committedRows = await _commitStrategy.CommitAsync(context, cancellationToken).ConfigureAwait(false);

            session.ProcessingNode = null;
            session.ProcessingStartedOn = null;
            await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Committed, cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(session, "CommitCompleted", $"Committed {committedRows} adjustment rows.", cancellationToken).ConfigureAwait(false);
            return MapSession(session);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment import commit failed SessionId={SessionId}", sessionId);
            await ClearProcessingAsync(sessionId, cancellationToken).ConfigureAwait(false);
            await MarkFailureAsync(sessionId, "Commit", ex, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    public async Task<ImportSessionDto> ResumeAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureAdjustmentSession(session);
        await WriteAuditAsync(session, "ResumeRequested", "Adjustment import resume requested.", cancellationToken).ConfigureAwait(false);

        await _recoveryService.ResumeAsync(sessionId).ConfigureAwait(false);
        session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        EnsureAdjustmentSession(session);
        return MapSession(session);
    }

    private async Task<ImportWorkbookResult> ReadWorkbookAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
    }

    private static ImportValidationResponseDto MergeValidationResults(ImportValidationResult schemaResult, ImportValidationResult pipelineResult, int totalRows)
    {
        var errors = schemaResult.Errors.Concat(pipelineResult.Errors).Distinct().ToList();
        var invalidRows = Math.Max(schemaResult.InvalidRowCount, pipelineResult.InvalidRowCount);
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

    private static AdjustmentImportContext BuildAdjustmentContext(ImportSession session)
    {
        if (!session.PayGroupId.HasValue || !session.WageDateFrom.HasValue)
        {
            throw new AppException("Adjustment import session is missing pay group or wage period details.");
        }

        return new AdjustmentImportContext
        {
            SessionId = session.SessionId,
            PayGroupId = session.PayGroupId.Value,
            WageMonth = session.WageDateFrom.Value.Month,
            WageYear = session.WageDateFrom.Value.Year,
            ImportType = AdjustmentImportTypeMapper.FromImportType(session.ImportType),
            UserName = session.UploadedBy
        };
    }

    private static AdjustmentImportReviewRowDto MapReviewRow(AdjustmentImportStageRecord row)
    {
        return new AdjustmentImportReviewRowDto
        {
            StageRowId = row.StageRowId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            EmployeeName = row.EmployeeName,
            EmployeeId = row.EmployeeId,
            ComponentCode = row.ComponentCode,
            ComponentId = row.ComponentId,
            Amount = row.Amount,
            Remarks = row.Remarks,
            IsValid = row.IsValid,
            ValidationErrors = row.ValidationErrors,
            HasConflict = HasConflict(row.ValidationErrors),
            ConflictReason = HasConflict(row.ValidationErrors) ? row.ValidationErrors : null
        };
    }

    private static bool HasConflict(string? validationErrors)
    {
        if (string.IsNullOrWhiteSpace(validationErrors))
        {
            return false;
        }

        return validationErrors.Contains("conflict", StringComparison.OrdinalIgnoreCase)
               || validationErrors.Contains("already committed", StringComparison.OrdinalIgnoreCase);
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

    private void EnsureValidUpload(IFormFile file)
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
    }

    private static void EnsureAdjustmentSession(ImportSession session)
    {
        if (!ImportTypes.IsAdjustmentImportType(session.ImportType))
        {
            throw new AppException("This workflow service supports only adjustment import sessions.");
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
            if (!ImportTypes.IsAdjustmentImportType(session.ImportType))
            {
                return;
            }

            var nextState = actionName is "Validate" or "Commit"
                ? ImportWorkflowState.RecoverableFailure
                : ImportWorkflowState.Failed;

            // Preserve a successfully committed session when a concurrent loser arrives late.
            if (session.WorkflowState != ImportWorkflowState.Committed && session.WorkflowState != nextState)
            {
                if (nextState == ImportWorkflowState.RecoverableFailure)
                {
                    session = await _orchestrationService.AdvanceStateAsync(sessionId, nextState, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    session.WorkflowState = nextState;
                    await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
                }
            }

            await WriteAuditAsync(session, actionName + "Failed", exception.Message, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception failureTrackingException)
        {
            _logger.LogWarning(failureTrackingException, "Adjustment import failure bookkeeping could not be completed SessionId={SessionId} ActionName={ActionName}", sessionId, actionName);
        }
    }
}
