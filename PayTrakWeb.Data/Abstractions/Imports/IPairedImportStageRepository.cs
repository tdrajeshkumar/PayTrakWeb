using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IPairedImportStageRepository
{
    Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task BulkInsertAsync(Guid sessionId, IReadOnlyCollection<PairedImportStageRecord> rows, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PairedImportStageRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
