using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface ILeaveReimbursementImportStageRepository
{
    Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task BulkInsertAsync(Guid sessionId, IReadOnlyCollection<LeaveReimbursementImportStageRecord> rows, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LeaveReimbursementImportStageRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
