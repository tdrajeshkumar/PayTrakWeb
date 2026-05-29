using PayTrakWeb.Business.Dtos.Common;

namespace PayTrakWeb.Business.Abstractions.Common;

public interface IGeneratedArtifactService
{
    Task<GeneratedArtifact> SaveAsync(
        string moduleName,
        string sessionId,
        string fileName,
        string contentType,
        byte[] content,
        CancellationToken cancellationToken = default);

    Task<GeneratedArtifact?> ResolveAsync(
        string token,
        CancellationToken cancellationToken = default);

    Task<Stream> OpenAsync(
        string token,
        CancellationToken cancellationToken = default);
}
