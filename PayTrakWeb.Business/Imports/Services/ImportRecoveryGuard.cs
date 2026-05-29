using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportRecoveryGuard
{
    public bool CanResume(ImportSession session)
    {
        if (session.ProcessingStartedOn.HasValue)
        {
            return false;
        }

        return session.WorkflowState is
            ImportWorkflowState.Uploaded or
            ImportWorkflowState.SchemaValidated or
            ImportWorkflowState.AwaitingReview or
            ImportWorkflowState.ReadyForCommit or
            ImportWorkflowState.Paused or
            ImportWorkflowState.RecoverableFailure;
    }

    public void EnsureCanResume(ImportSession session)
    {
        if (session.WorkflowState == ImportWorkflowState.Archived)
        {
            throw new AppException("Archived import sessions cannot be resumed.");
        }

        if (session.WorkflowState == ImportWorkflowState.Committed)
        {
            throw new AppException("Committed import sessions cannot be resumed.");
        }

        if (session.ProcessingStartedOn.HasValue)
        {
            throw new AppException($"Import session '{session.SessionId}' is already being resumed or processed.");
        }

        if (!CanResume(session))
        {
            throw new AppException($"Import session '{session.SessionId}' is not in a recoverable state.");
        }
    }
}
