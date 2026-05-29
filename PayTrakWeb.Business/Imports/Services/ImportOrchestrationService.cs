using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportOrchestrationService : IImportOrchestrationService
{
    private readonly IImportExecutionResolver _executionResolver;
    private readonly IImportSessionRepository _repository;
    private readonly IImportWorkflowGuard _workflowGuard;

    public ImportOrchestrationService(
        IImportExecutionResolver executionResolver,
        IImportSessionRepository repository,
        IImportWorkflowGuard workflowGuard)
    {
        _executionResolver = executionResolver;
        _repository = repository;
        _workflowGuard = workflowGuard;
    }

    public async Task<ImportSession> CreateSessionAsync(
        ImportExecutionContext executionContext,
        string uploadedBy,
        int? payGroupId,
        DateTime? wageDateFrom,
        DateTime? wageDateTo,
        CancellationToken cancellationToken = default)
    {
        var definition = _executionResolver.Resolve(executionContext);
        var now = DateTime.UtcNow;
        var ownership = executionContext.Ownership;
        var session = new ImportSession
        {
            ImportType = definition.WorkflowName,
            WorkflowFamily = definition.WorkflowFamily,
            ChangeMode = definition.ChangeMode,
            WorkspaceHostType = definition.WorkspaceHostType,
            FileName = string.Empty,
            UploadedBy = uploadedBy,
            OwnerId = string.IsNullOrWhiteSpace(ownership.OwnerId) ? uploadedBy : ownership.OwnerId,
            SessionScope = ownership.Scope == SessionScope.User ? definition.SessionScope : ownership.Scope,
            OwnershipKey = ownership.OwnershipKey,
            UploadedOn = now,
            LastUpdatedOn = now,
            WorkflowState = ImportWorkflowState.Draft,
            PayGroupId = payGroupId,
            WageDateFrom = wageDateFrom,
            WageDateTo = wageDateTo
        };

        await _repository.CreateAsync(Map(session), cancellationToken).ConfigureAwait(false);
        return session;
    }

    public async Task<ImportSession> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var record = await _repository.GetAsync(sessionId, cancellationToken).ConfigureAwait(false);
        if (record is null)
        {
            throw new AppException($"Import session '{sessionId}' was not found.");
        }

        return Map(record);
    }

    public async Task<ImportSession> AdvanceStateAsync(Guid sessionId, ImportWorkflowState state, CancellationToken cancellationToken = default)
    {
        var session = await GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        _workflowGuard.EnsureCanTransition(session.WorkflowState, state);
        session.WorkflowState = state;
        session.LastUpdatedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(Map(session), cancellationToken).ConfigureAwait(false);
        return session;
    }

    public Task UpdateSessionAsync(ImportSession session, CancellationToken cancellationToken = default)
    {
        session.LastUpdatedOn = DateTime.UtcNow;
        return _repository.UpdateAsync(Map(session), cancellationToken);
    }

    private static ImportSessionRecord Map(ImportSession session)
    {
        return new ImportSessionRecord
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            WorkflowFamily = (int)session.WorkflowFamily,
            ChangeMode = (int)session.ChangeMode,
            WorkspaceHostType = (int)session.WorkspaceHostType,
            FileName = session.FileName,
            UploadedBy = session.UploadedBy,
            OwnerId = session.OwnerId,
            SessionScope = (int)session.SessionScope,
            OwnershipKey = session.OwnershipKey,
            UploadedOn = session.UploadedOn,
            LastUpdatedOn = session.LastUpdatedOn,
            WorkflowState = (int)session.WorkflowState,
            TotalRows = session.TotalRows,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            HasDuplicates = session.HasDuplicates,
            PayGroupId = session.PayGroupId,
            WageDateFrom = session.WageDateFrom,
            WageDateTo = session.WageDateTo,
            StoredFileName = session.StoredFileName,
            StoredFilePath = session.StoredFilePath,
            IsBackgroundExecutionEnabled = session.IsBackgroundExecutionEnabled,
            ProcessingNode = session.ProcessingNode,
            ProcessingStartedOn = session.ProcessingStartedOn
        };
    }

    private static ImportSession Map(ImportSessionRecord record)
    {
        return new ImportSession
        {
            SessionId = record.SessionId,
            ImportType = record.ImportType,
            WorkflowFamily = (WorkflowFamily)record.WorkflowFamily,
            ChangeMode = (ChangeMode)record.ChangeMode,
            WorkspaceHostType = (WorkspaceHostType)record.WorkspaceHostType,
            FileName = record.FileName,
            UploadedBy = record.UploadedBy,
            OwnerId = record.OwnerId,
            SessionScope = record.SessionScope == 0 ? SessionScope.User : (SessionScope)record.SessionScope,
            OwnershipKey = record.OwnershipKey,
            UploadedOn = record.UploadedOn,
            LastUpdatedOn = record.LastUpdatedOn,
            WorkflowState = (ImportWorkflowState)record.WorkflowState,
            TotalRows = record.TotalRows,
            ValidRows = record.ValidRows,
            InvalidRows = record.InvalidRows,
            HasDuplicates = record.HasDuplicates,
            PayGroupId = record.PayGroupId,
            WageDateFrom = record.WageDateFrom,
            WageDateTo = record.WageDateTo,
            StoredFileName = record.StoredFileName,
            StoredFilePath = record.StoredFilePath,
            IsBackgroundExecutionEnabled = record.IsBackgroundExecutionEnabled,
            ProcessingNode = record.ProcessingNode,
            ProcessingStartedOn = record.ProcessingStartedOn
        };
    }
}
