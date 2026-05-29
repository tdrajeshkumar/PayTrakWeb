using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class LocalImportFileStorageService : IImportFileStorageService
{
    private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();
    private readonly string _rootPath;

    public LocalImportFileStorageService(IOptions<ImportStorageOptions> options)
    {
        _rootPath = options.Value.RootPath;
    }

    public async Task<string> SaveAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_rootPath);
        var sessionDirectory = Path.Combine(_rootPath, sessionId.ToString("N"));
        Directory.CreateDirectory(sessionDirectory);
        var sanitizedFileName = SanitizeFileName(file.FileName);
        var storedFileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{sanitizedFileName}";
        var filePath = Path.Combine(sessionDirectory, storedFileName);

        await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
        return filePath;
    }

    public Task<Stream> OpenReadAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var filePath = GetLatestFilePath(sessionId);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new AppException($"Import file was not found for session '{sessionId}'.");
        }

        Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }

    public Task<long?> GetFileSizeAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var filePath = GetLatestFilePath(sessionId);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return Task.FromResult<long?>(null);
        }

        var fileInfo = new FileInfo(filePath);
        return Task.FromResult<long?>(fileInfo.Length);
    }

    public Task<bool> ExistsAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(!string.IsNullOrWhiteSpace(GetLatestFilePath(sessionId)));
    }

    public Task DeleteAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var sessionDirectory = Path.Combine(_rootPath, sessionId.ToString("N"));
        if (Directory.Exists(sessionDirectory))
        {
            Directory.Delete(sessionDirectory, true);
        }

        return Task.CompletedTask;
    }

    private string? GetLatestFilePath(Guid sessionId)
    {
        var sessionDirectory = Path.Combine(_rootPath, sessionId.ToString("N"));
        if (!Directory.Exists(sessionDirectory))
        {
            return null;
        }

        return Directory.GetFiles(sessionDirectory).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
    }

    private static string SanitizeFileName(string fileName)
    {
        var safeName = Path.GetFileName(fileName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = "import.xlsx";
        }

        foreach (var invalidChar in InvalidFileNameChars)
        {
            safeName = safeName.Replace(invalidChar, '_');
        }

        return safeName;
    }
}
