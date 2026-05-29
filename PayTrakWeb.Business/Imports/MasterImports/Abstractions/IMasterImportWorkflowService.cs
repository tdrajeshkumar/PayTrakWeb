using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.MasterImports.Models;

namespace PayTrakWeb.Business.Imports.MasterImports.Abstractions;

public interface IMasterImportWorkflowService
{
    Task<ImportSessionDto> CreateSessionAsync(string masterName, string uploadedBy, CancellationToken cancellationToken = default);

    Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default);

    Task<MasterImportReviewResult> ImportDumpAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<MasterImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<MasterImportReviewResult> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<FileContentResultModel> DownloadLogAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
