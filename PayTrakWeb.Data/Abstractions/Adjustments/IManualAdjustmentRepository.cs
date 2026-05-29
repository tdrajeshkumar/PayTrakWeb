using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Data.Abstractions.Adjustments;

public interface IManualAdjustmentRepository
{
    Task<int> CommitAsync(
        int wageMonth,
        int wageYear,
        DateTime payDate,
        IReadOnlyCollection<ManualAdjustmentCommitRecord> rows,
        Guid operationId,
        CancellationToken cancellationToken = default);
}
