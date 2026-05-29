using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IImportSessionRepository
{
    Task CreateAsync(ImportSessionRecord session, CancellationToken cancellationToken = default);

    Task<ImportSessionRecord?> GetAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task UpdateAsync(ImportSessionRecord session, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImportSessionRecord>> GetExpiredAsync(DateTime cutoffUtc, CancellationToken cancellationToken = default);
}
