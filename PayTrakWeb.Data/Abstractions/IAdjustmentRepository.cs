using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions;

public interface IAdjustmentRepository
{
    Task<List<TransactionGridRecord>> RetrieveAsync(
        int payGroupId,
        DateTime wageFrom,
        DateTime wageTo,
        int componentTypeId,
        string employeeCodes,
        CancellationToken cancellationToken = default);
}
