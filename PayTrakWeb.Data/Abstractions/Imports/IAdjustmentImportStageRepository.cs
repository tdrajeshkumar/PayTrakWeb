using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IAdjustmentImportStageRepository
{
    Task BulkInsertAsync(
        Guid sessionId,
        IReadOnlyCollection<AdjustmentImportStageRecord> rows,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdjustmentImportStageRecord>> GetBySessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<AdjustmentImportStageRecord> Rows, int TotalRows)> GetPagedAsync(
        Guid sessionId,
        int pageNumber,
        int pageSize,
        bool? isValid,
        bool? conflictRowsOnly,
        string? employeeCode,
        string? componentCode,
        string? validationErrorContains,
        string? sortBy,
        bool sortDescending,
        CancellationToken cancellationToken = default);

    Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
