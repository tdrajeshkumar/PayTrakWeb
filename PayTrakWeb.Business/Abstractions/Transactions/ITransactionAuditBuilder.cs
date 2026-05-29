using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITransactionAuditBuilder
{
    List<TransactionAuditEntry> Build(
        TransactionSaveRequestDto request,
        string userName);
}
