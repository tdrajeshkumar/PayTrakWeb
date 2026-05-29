using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IImportWorkbookVersionRepository
{
    Task<ImportWorkbookVersionRecord> CreateAsync(ImportWorkbookVersionRecord record, CancellationToken cancellationToken = default);

    Task<ImportWorkbookVersionRecord?> GetLatestAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task MarkCommittedAsync(Guid sessionId, Guid versionId, CancellationToken cancellationToken = default);
}
