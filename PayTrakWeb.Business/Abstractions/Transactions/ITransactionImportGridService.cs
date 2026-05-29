using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Dtos.Transactions;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITransactionImportGridService
{
    Task<TransactionImportPreviewResultDto> BuildPreviewAsync(
        TransactionImportPreviewRequestDto request,
        IFormFile file,
        CancellationToken cancellationToken = default);
}
