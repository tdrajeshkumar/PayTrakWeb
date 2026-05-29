using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportWorkflowGuard : IImportWorkflowGuard
{
    private static readonly IReadOnlyDictionary<ImportWorkflowState, ImportWorkflowState[]> AllowedTransitions =
        new Dictionary<ImportWorkflowState, ImportWorkflowState[]>
        {
            [ImportWorkflowState.Draft] = [ImportWorkflowState.Uploaded, ImportWorkflowState.Failed],
            [ImportWorkflowState.Uploaded] = [ImportWorkflowState.SchemaValidated, ImportWorkflowState.Failed, ImportWorkflowState.RecoverableFailure, ImportWorkflowState.Paused],
            [ImportWorkflowState.SchemaValidated] = [ImportWorkflowState.Staged, ImportWorkflowState.Failed, ImportWorkflowState.RecoverableFailure, ImportWorkflowState.Paused],
            [ImportWorkflowState.Staged] = [ImportWorkflowState.AwaitingReview, ImportWorkflowState.ReadyForCommit, ImportWorkflowState.Failed, ImportWorkflowState.RecoverableFailure],
            [ImportWorkflowState.AwaitingReview] = [ImportWorkflowState.ReadyForCommit, ImportWorkflowState.Paused, ImportWorkflowState.Failed, ImportWorkflowState.RecoverableFailure],
            [ImportWorkflowState.ReadyForCommit] = [ImportWorkflowState.Committed, ImportWorkflowState.Paused, ImportWorkflowState.Failed, ImportWorkflowState.RecoverableFailure],
            [ImportWorkflowState.Committed] = [ImportWorkflowState.Archived],
            [ImportWorkflowState.Failed] = [ImportWorkflowState.RecoverableFailure, ImportWorkflowState.Archived],
            [ImportWorkflowState.Paused] = [ImportWorkflowState.Uploaded, ImportWorkflowState.SchemaValidated, ImportWorkflowState.AwaitingReview, ImportWorkflowState.ReadyForCommit, ImportWorkflowState.RecoverableFailure, ImportWorkflowState.Archived],
            [ImportWorkflowState.RecoverableFailure] = [ImportWorkflowState.Uploaded, ImportWorkflowState.SchemaValidated, ImportWorkflowState.AwaitingReview, ImportWorkflowState.ReadyForCommit, ImportWorkflowState.Archived],
            [ImportWorkflowState.Archived] = []
        };

    public void EnsureCanTransition(ImportWorkflowState currentState, ImportWorkflowState nextState)
    {
        if (currentState == nextState)
        {
            return;
        }

        if (!AllowedTransitions.TryGetValue(currentState, out var allowedStates) || !allowedStates.Contains(nextState))
        {
            throw new AppException($"Cannot transition import workflow from '{currentState}' to '{nextState}'.");
        }
    }

    public void EnsureOperationAllowed(ImportSession session, string operationName)
    {
        if (session.ProcessingStartedOn.HasValue)
        {
            throw new AppException($"Import session '{session.SessionId}' is already processing on '{session.ProcessingNode ?? "unknown"}'.");
        }

        if (session.WorkflowState is ImportWorkflowState.Committed or ImportWorkflowState.Archived)
        {
            throw new AppException($"Operation '{operationName}' is not allowed when the session is '{session.WorkflowState}'.");
        }

        if (string.Equals(operationName, "Commit", StringComparison.OrdinalIgnoreCase) &&
            session.WorkflowState != ImportWorkflowState.ReadyForCommit)
        {
            throw new AppException($"Operation '{operationName}' is not allowed when the session is '{session.WorkflowState}'.");
        }

        if (string.Equals(operationName, "Stage", StringComparison.OrdinalIgnoreCase) &&
            session.WorkflowState is ImportWorkflowState.ReadyForCommit or ImportWorkflowState.AwaitingReview)
        {
            throw new AppException($"Operation '{operationName}' is not allowed when the session is '{session.WorkflowState}'.");
        }
    }
}
