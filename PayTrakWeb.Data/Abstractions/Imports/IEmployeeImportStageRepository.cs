using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IEmployeeImportStageRepository
{
    Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task BulkInsertAsync(Guid sessionId, IReadOnlyCollection<EmployeeImportStageRecord> rows, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeImportStageRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
