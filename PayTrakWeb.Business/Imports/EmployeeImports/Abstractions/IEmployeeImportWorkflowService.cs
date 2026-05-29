using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.EmployeeImports.Models;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;

public interface IEmployeeImportWorkflowService
{
    Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default);

    Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> StageAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<EmployeeImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
