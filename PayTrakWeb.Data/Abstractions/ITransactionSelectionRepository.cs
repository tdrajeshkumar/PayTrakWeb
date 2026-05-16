using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions;

public interface ITransactionSelectionRepository
{
    Task SaveAsync(
        TransactionSelectionSaveRequest request,
        CancellationToken cancellationToken = default);

    Task<List<TransactionEmployeeRecord>> LoadAsync(
        TransactionSelectionLoadRequest request,
        CancellationToken cancellationToken = default);

    Task ClearAsync(
        TransactionSelectionLoadRequest request,
        CancellationToken cancellationToken = default);
}
