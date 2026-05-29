using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IFixedSalaryImportStagingRepository
{
    Task BulkInsertAsync(Guid sessionId, List<FixedSalaryImportDumpRecord> rows, CancellationToken cancellationToken = default);

    Task<List<FixedSalaryImportDumpRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
