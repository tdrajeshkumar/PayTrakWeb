using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions;

public interface ITransactionGridRepository
{
    Task<List<TransactionGridRecord>> RetrieveAllAsync(
        string tableName,
        int payGroupId,
        int componentTypeId,
        int calculationTypeId,
        DateTime wageFrom,
        DateTime wageTo,
        CancellationToken cancellationToken = default);

    Task<List<TransactionGridRecord>> RetrieveSelectionAsync(
        string tableName,
        int payGroupId,
        int componentTypeId,
        DateTime wageFrom,
        DateTime wageTo,
        string employeeCodes,
        CancellationToken cancellationToken = default);
}
