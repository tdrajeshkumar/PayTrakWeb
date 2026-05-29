using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions;

public interface ITransactionComponentRepository
{
    Task<List<TransactionComponentRecord>> GetComponentsAsync(
        int payGroupId,
        int componentTypeId,
        int? calculationTypeId,
        CancellationToken cancellationToken = default);
}
