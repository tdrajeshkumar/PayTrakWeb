using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Data.Abstractions.Adjustments;

public interface IAdjustmentLedgerRepository
{
    Task<PagedDataResult<AdjustmentLedgerRowRecord>> QueryAsync(
        AdjustmentLedgerQueryRecord query,
        CancellationToken cancellationToken = default);

    Task<AdjustmentLedgerSummaryRecord> GetSummaryAsync(
        AdjustmentLedgerQueryRecord query,
        CancellationToken cancellationToken = default);

    Task<PagedDataResult<AdjustmentEmployeeHistoryRowRecord>> QueryEmployeeHistoryAsync(
        AdjustmentEmployeeHistoryQueryRecord query,
        CancellationToken cancellationToken = default);
}
