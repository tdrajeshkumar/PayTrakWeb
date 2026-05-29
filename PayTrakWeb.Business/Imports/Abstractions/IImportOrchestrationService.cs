using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportOrchestrationService
{
    Task<ImportSession> CreateSessionAsync(
        ImportExecutionContext executionContext,
        string uploadedBy,
        int? payGroupId,
        DateTime? wageDateFrom,
        DateTime? wageDateTo,
        CancellationToken cancellationToken = default);

    Task<ImportSession> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSession> AdvanceStateAsync(Guid sessionId, ImportWorkflowState state, CancellationToken cancellationToken = default);

    Task UpdateSessionAsync(ImportSession session, CancellationToken cancellationToken = default);
}
