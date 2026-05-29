using PayTrakWeb.Data.Models.Reconciliation;

namespace PayTrakWeb.Data.Abstractions.Reconciliation;

public interface IReconciliationRepository
{
    Task<ReconciliationPagedDataResult<ReconciliationVarianceRowRecord>> QueryAsync(
        ReconciliationQueryRecord query,
        CancellationToken cancellationToken = default);
}
