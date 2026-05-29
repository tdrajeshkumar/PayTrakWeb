using Microsoft.Extensions.Configuration;
using PayTrakWeb.Business.Abstractions.Common;
using PayTrakWeb.Business.Dtos.Common;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services.Common;

public sealed class GeneratedArtifactService : IGeneratedArtifactService
{
    private readonly string _rootPath;

    public GeneratedArtifactService(IConfiguration configuration)
    {
        _rootPath = configuration["GeneratedArtifacts:RootPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "Generated");
    }

    public async Task<GeneratedArtifact> SaveAsync(
        string moduleName,
        string sessionId,
        string fileName,
        string contentType,
        byte[] content,
        CancellationToken cancellationToken = default)
    {
        var safeModule = SanitizeSegment(moduleName, "Module");
        var safeSession = SanitizeSegment(sessionId, "Session");
        var safeFileName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
        {
            throw new AppException("Generated file name is required.");
        }

        var folder = Path.Combine(_rootPath, safeModule, safeSession);
        Directory.CreateDirectory(folder);

        var filePath = Path.Combine(folder, safeFileName);
        await File.WriteAllBytesAsync(filePath, content, cancellationToken).ConfigureAwait(false);

        return BuildArtifact(safeModule, safeSession, safeFileName, contentType);
    }

    public Task<GeneratedArtifact?> ResolveAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        var parsed = ParseToken(token);
        if (parsed is null)
        {
            return Task.FromResult<GeneratedArtifact?>(null);
        }

        var artifact = BuildArtifact(parsed.Value.ModuleName, parsed.Value.SessionId, parsed.Value.FileName, string.Empty);
        return Task.FromResult(File.Exists(artifact.FilePath) ? artifact : null);
    }

    public async Task<Stream> OpenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        var artifact = await ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        if (artifact is null)
        {
            throw new AppException("The generated file could not be found.");
        }

        return File.OpenRead(artifact.FilePath);
    }

    private GeneratedArtifact BuildArtifact(string moduleName, string sessionId, string fileName, string contentType)
    {
        return new GeneratedArtifact
        {
            ModuleName = moduleName,
            SessionId = sessionId,
            FileName = fileName,
            FilePath = Path.Combine(_rootPath, moduleName, sessionId, fileName),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? ResolveContentType(fileName) : contentType,
            Token = $"{moduleName}/{sessionId}/{fileName}"
        };
    }

    private static (string ModuleName, string SessionId, string FileName)? ParseToken(string token)
    {
        var normalized = (token ?? string.Empty).Replace('\\', '/');
        var parts = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 3)
        {
            return null;
        }

        var module = SanitizeSegment(parts[0], string.Empty);
        var session = SanitizeSegment(parts[1], string.Empty);
        var file = Path.GetFileName(parts[2]);
        if (string.IsNullOrWhiteSpace(module) || string.IsNullOrWhiteSpace(session) || string.IsNullOrWhiteSpace(file))
        {
            return null;
        }

        return (module, session, file);
    }

    private static string SanitizeSegment(string value, string fallback)
    {
        var safe = new string((value ?? string.Empty)
            .Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_')
            .ToArray());

        return string.IsNullOrWhiteSpace(safe) ? fallback : safe;
    }

    private static string ResolveContentType(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".csv" => "text/csv",
            _ => "application/octet-stream"
        };
    }
}
