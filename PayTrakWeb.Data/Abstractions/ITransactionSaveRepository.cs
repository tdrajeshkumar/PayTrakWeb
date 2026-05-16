using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions;

public interface ITransactionSaveRepository
{
    Task<int> SaveVariableTransactionsAsync(
        string tableName,
        IReadOnlyCollection<TransactionPersistenceRow> rows,
        CancellationToken cancellationToken = default);
}
