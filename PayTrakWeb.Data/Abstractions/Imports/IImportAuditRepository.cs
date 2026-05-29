using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IImportAuditRepository
{
    Task WriteAsync(ImportAuditEntry entry, CancellationToken cancellationToken = default);

    Task<List<ImportAuditEntry>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
