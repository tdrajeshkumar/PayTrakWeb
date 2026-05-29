using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportSessionRecoveryService : IImportSessionRecoveryService
{
    private readonly IImportSessionRepository _sessionRepository;
    private readonly IImportAuditRepository _auditRepository;
    private readonly ImportRecoveryGuard _recoveryGuard;
    private readonly ILogger<ImportSessionRecoveryService> _logger;

    public ImportSessionRecoveryService(
        IImportSessionRepository sessionRepository,
        IImportAuditRepository auditRepository,
        ImportRecoveryGuard recoveryGuard,
        ILogger<ImportSessionRecoveryService> logger)
    {
        _sessionRepository = sessionRepository;
        _auditRepository = auditRepository;
        _recoveryGuard = recoveryGuard;
        _logger = logger;
    }

    public async Task<ImportSession?> RecoverAsync(Guid sessionId)
    {
        var record = await _sessionRepository.GetAsync(sessionId).ConfigureAwait(false);
        if (record is null)
        {
            return null;
        }

        var session = Map(record);
        if (!_recoveryGuard.CanResume(session))
        {
            return null;
        }

        if (session.WorkflowState == ImportWorkflowState.Failed)
        {
            session.WorkflowState = ImportWorkflowState.RecoverableFailure;
            session.LastUpdatedOn = DateTime.UtcNow;
            await _sessionRepository.UpdateAsync(Map(session)).ConfigureAwait(false);
            await WriteAuditAsync(session, "Recover", $"Session marked as {session.WorkflowState}.").ConfigureAwait(false);
        }

        return session;
    }

    public async Task<bool> CanResumeAsync(Guid sessionId)
    {
        var record = await _sessionRepository.GetAsync(sessionId).ConfigureAwait(false);
        return record is not null && _recoveryGuard.CanResume(Map(record));
    }

    public async Task ResumeAsync(Guid sessionId)
    {
        var record = await _sessionRepository.GetAsync(sessionId).ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        var session = Map(record);
        _recoveryGuard.EnsureCanResume(session);

        session.WorkflowState = session.WorkflowState switch
        {
            ImportWorkflowState.RecoverableFailure => ImportWorkflowState.Uploaded,
            ImportWorkflowState.Paused => ImportWorkflowState.Uploaded,
            _ => session.WorkflowState
        };
        session.LastUpdatedOn = DateTime.UtcNow;
        await _sessionRepository.UpdateAsync(Map(session)).ConfigureAwait(false);
        await WriteAuditAsync(session, "Resume", $"Session resumed in state {session.WorkflowState}.").ConfigureAwait(false);
        _logger.LogInformation("Import session resumed SessionId={SessionId} WorkflowState={WorkflowState}", session.SessionId, session.WorkflowState);
    }

    private Task WriteAuditAsync(ImportSession session, string actionName, string details)
    {
        return _auditRepository.WriteAsync(new ImportAuditEntry
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            WorkflowState = (int)session.WorkflowState,
            ActionName = actionName,
            ActionBy = session.UploadedBy,
            Details = details
        });
    }

    private static ImportSession Map(ImportSessionRecord record)
    {
        return new ImportSession
        {
            SessionId = record.SessionId,
            ImportType = record.ImportType,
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

    private static ImportSessionRecord Map(ImportSession session)
    {
        return new ImportSessionRecord
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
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
}
