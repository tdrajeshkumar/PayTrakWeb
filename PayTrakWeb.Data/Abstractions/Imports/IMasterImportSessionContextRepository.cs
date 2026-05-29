using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IMasterImportSessionContextRepository
{
    Task SaveAsync(MasterImportSessionContextRecord record, CancellationToken cancellationToken = default);

    Task<MasterImportSessionContextRecord?> GetAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<Guid?> GetLatestOpenSessionIdAsync(string masterName, string uploadedBy, CancellationToken cancellationToken = default);
}
