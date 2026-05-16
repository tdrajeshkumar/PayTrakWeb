using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Grid;

namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionWorkspaceService
{
    Task<TransactionWorkspaceDto> BuildWorkspaceAsync(
        TransactionModuleType moduleType,
        CancellationToken cancellationToken = default);

    Task<TransactionGridResultDto> LoadGridAsync(
        TransactionModuleType moduleType,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default);
}
