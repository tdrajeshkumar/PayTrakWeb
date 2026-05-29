using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Dtos.Transactions;

namespace PayTrakWeb.Business.Abstractions.Transactions;

public interface ITaxAdjustmentImportSessionService
{
    Task<TaxAdjustmentImportUploadResultDto> StoreWorkbookAsync(
        Guid? sessionId,
        int payGroupId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        IFormFile file,
        string uploadedBy,
        CancellationToken cancellationToken = default);

    Task MarkCommittedAsync(Guid sessionId, Guid workbookVersionId, CancellationToken cancellationToken = default);
}
