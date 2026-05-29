using Microsoft.AspNetCore.Http;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportFileStorageService
{
    Task<string> SaveAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<long?> GetFileSizeAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
