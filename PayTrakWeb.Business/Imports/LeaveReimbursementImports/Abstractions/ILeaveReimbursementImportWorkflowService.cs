using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;

public interface ILeaveReimbursementImportWorkflowService
{
    Task<ImportSessionDto> CreateSessionAsync(CreateImportSessionRequestDto request, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default);

    Task<ImportValidationResponseDto> ValidateAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> StageAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<LeaveReimbursementImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
