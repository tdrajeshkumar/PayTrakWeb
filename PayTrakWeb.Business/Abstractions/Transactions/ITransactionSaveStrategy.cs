using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Operations;
using PayTrakWeb.Business.Dtos.Transactions.Save;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITransactionSaveStrategy
{
    bool CanHandle(TransactionModuleConfigurationDto configuration);

    Task<TransactionSaveResultDto> SaveAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionSaveRequestDto request,
        TransactionSaveOperationContextDto operationContext,
        CancellationToken cancellationToken = default);
}
