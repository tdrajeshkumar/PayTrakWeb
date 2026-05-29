using PayTrakWeb.Business.Reconciliation.Models;
using PayTrakWeb.Business.Reconciliation.Queries;

namespace PayTrakWeb.Business.Reconciliation.Contracts;

public interface IReconciliationQueryService
{
    Task<PagedResult<ReconciliationVarianceRow>> QueryAsync(
        ReconciliationQuery query,
        CancellationToken cancellationToken = default);

    ReconciliationQueryDiagnostics LastDiagnostics { get; }
}
