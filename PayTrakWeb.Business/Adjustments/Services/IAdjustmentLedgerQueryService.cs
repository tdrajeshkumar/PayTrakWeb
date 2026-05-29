using PayTrakWeb.Business.Adjustments.Models;
using PayTrakWeb.Business.Adjustments.Queries;

namespace PayTrakWeb.Business.Adjustments.Services;

public interface IAdjustmentLedgerQueryService
{
    Task<PagedResult<AdjustmentLedgerRow>> QueryAsync(
        AdjustmentLedgerQuery query,
        CancellationToken cancellationToken = default);

    Task<AdjustmentLedgerSummary> GetSummaryAsync(
        AdjustmentLedgerQuery query,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AdjustmentEmployeeHistoryRow>> QueryEmployeeHistoryAsync(
        AdjustmentEmployeeHistoryQuery query,
        CancellationToken cancellationToken = default);
}
