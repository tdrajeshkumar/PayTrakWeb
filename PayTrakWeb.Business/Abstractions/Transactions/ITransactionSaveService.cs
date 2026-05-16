using PayTrakWeb.Business.Dtos.Transactions.Save;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITransactionSaveService
{
    Task<TransactionSaveResultDto> SaveAsync(
        TransactionSaveRequestDto request,
        CancellationToken cancellationToken = default);
}
