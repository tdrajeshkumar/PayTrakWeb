using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.PairedImports.Models;

namespace PayTrakWeb.Business.Imports.PairedImports.Abstractions;

public interface IPairedImportWorkflowService
{
    Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default);

    Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> StageAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<PairedImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
