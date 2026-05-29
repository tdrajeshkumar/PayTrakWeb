using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Data.Abstractions.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportCleanupService : IImportCleanupService
{
    private readonly IImportSessionRepository _sessionRepository;
    private readonly IFixedSalaryImportStagingRepository _stagingRepository;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly ImportProcessingOptions _options;
    private readonly ILogger<ImportCleanupService> _logger;

    public ImportCleanupService(
        IImportSessionRepository sessionRepository,
        IFixedSalaryImportStagingRepository stagingRepository,
        IImportFileStorageService fileStorageService,
        IOptions<ImportProcessingOptions> options,
        ILogger<ImportCleanupService> logger)
    {
        _sessionRepository = sessionRepository;
        _stagingRepository = stagingRepository;
        _fileStorageService = fileStorageService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task CleanupExpiredSessionsAsync()
    {
        var cutoff = DateTime.UtcNow.AddHours(-Math.Abs(_options.ExpiredSessionRetentionHours));
        var sessions = await _sessionRepository.GetExpiredAsync(cutoff).ConfigureAwait(false);
        foreach (var session in sessions)
        {
            await _stagingRepository.ClearAsync(session.SessionId).ConfigureAwait(false);
            await _fileStorageService.DeleteAsync(session.SessionId).ConfigureAwait(false);

            if (session.WorkflowState != (int)ImportWorkflowState.Archived)
            {
                session.WorkflowState = (int)ImportWorkflowState.Archived;
                session.LastUpdatedOn = DateTime.UtcNow;
                await _sessionRepository.UpdateAsync(session).ConfigureAwait(false);
            }
        }

        _logger.LogInformation("Import cleanup completed ExpiredSessionCount={ExpiredSessionCount} CutoffUtc={CutoffUtc}", sessions.Count, cutoff);
    }

    public async Task CleanupStageDataAsync(Guid sessionId)
    {
        await _stagingRepository.ClearAsync(sessionId).ConfigureAwait(false);
        _logger.LogInformation("Import staging cleanup completed SessionId={SessionId}", sessionId);
    }
}
