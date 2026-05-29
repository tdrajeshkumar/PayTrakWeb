using PayTrakWeb.Business.Dtos.Transactions.Operations;
using PayTrakWeb.Business.Dtos.Transactions.Save;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITransactionSaveService
{
    Task<TransactionSaveResultDto> SaveAsync(
        TransactionSaveRequestDto request,
        TransactionSaveOperationContextDto operationContext,
        CancellationToken cancellationToken = default);
}
