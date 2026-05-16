using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Transactions;

namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionSelectionService
{
    Task<OperationResultDto> SaveAsync(
        TransactionSelectionSaveRequestDto request,
        CancellationToken cancellationToken = default);

    Task<List<TransactionEmployeeDto>> LoadAsync(
        TransactionSelectionLoadRequestDto request,
        CancellationToken cancellationToken = default);

    Task<OperationResultDto> ClearAsync(
        TransactionSelectionLoadRequestDto request,
        CancellationToken cancellationToken = default);
}
