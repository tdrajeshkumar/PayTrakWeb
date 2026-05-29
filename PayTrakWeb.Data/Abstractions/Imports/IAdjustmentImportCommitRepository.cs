using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IAdjustmentImportCommitRepository
{
    Task<int> CommitAsync(
        int wageMonth,
        int wageYear,
        DateTime payDate,
        IReadOnlyCollection<AdjustmentImportCommitRecord> rows,
        Guid operationId,
        CancellationToken cancellationToken = default);
}
