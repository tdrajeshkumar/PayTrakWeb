using PayTrakWeb.Business.Dtos.Transactions.Grid;

namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionGridBuilder
{
    TransactionGridResultDto Build(TransactionRetrievalResultDto retrievalResult);
}
