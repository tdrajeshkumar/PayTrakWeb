using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions.Transactions;

public interface ITaxWorkspaceRepository
{
    Task<IReadOnlyList<TaxEntryComponentRecord>> GetTaxEntryComponentsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TransactionComponentRecord>> GetTaxAdjustmentComponentsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TdsLocationRecord>> GetTdsLocationsAsync(CancellationToken cancellationToken = default);

    Task<TaxEntryWorkspaceRecord> GetTaxEntryAsync(
        int payGroupId,
        string employeeCode,
        DateTime financialYearFrom,
        DateTime financialYearTo,
        CancellationToken cancellationToken = default);

    Task SaveTaxEntryAsync(TaxEntryWorkspaceRecord record, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TransactionGridRecord>> GetTaxAdjustmentRowsAsync(
        int payGroupId,
        DateTime financialYearFrom,
        DateTime financialYearTo,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default);

    Task<int> SaveTaxAdjustmentRowsAsync(
        IReadOnlyCollection<TransactionPersistenceRow> rows,
        Guid operationId,
        CancellationToken cancellationToken = default);
}
