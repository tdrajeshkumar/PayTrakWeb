using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Imports.AdjustmentImports.Dtos;
using PayTrakWeb.Business.Imports.Dtos;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Abstractions;

public interface IAdjustmentImportWorkflowService
{
    Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default);

    Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<PagedImportReviewResult<AdjustmentImportReviewRowDto>> ReviewAsync(
        AdjustmentImportReviewRequest request,
        CancellationToken cancellationToken = default);

    Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> ResumeAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
