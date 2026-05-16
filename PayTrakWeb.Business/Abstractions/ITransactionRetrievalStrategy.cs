using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Grid;

namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionRetrievalStrategy
{
    bool CanHandle(TransactionModuleConfigurationDto configuration);

    Task<TransactionRetrievalResultDto> RetrieveAllAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<TransactionRetrievalResultDto> RetrieveSelectionAsync(
        TransactionModuleConfigurationDto configuration,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default);
}
