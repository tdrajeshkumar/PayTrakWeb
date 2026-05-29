using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IMasterImportStageRepository
{
    Task ReplaceAsync(Guid sessionId, IReadOnlyCollection<MasterImportStageRecord> rows, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MasterImportStageRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task MarkCommittedAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
