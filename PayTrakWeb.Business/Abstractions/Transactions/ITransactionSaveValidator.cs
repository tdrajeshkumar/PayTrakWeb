using PayTrakWeb.Business.Dtos.Transactions.Save;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITransactionSaveValidator
{
    Task<List<TransactionValidationResultDto>> ValidateAsync(
        TransactionSaveRequestDto request,
        CancellationToken cancellationToken = default);
}
