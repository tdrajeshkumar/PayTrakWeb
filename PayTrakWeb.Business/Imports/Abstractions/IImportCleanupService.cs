namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportCleanupService
{
    Task CleanupExpiredSessionsAsync();

    Task CleanupStageDataAsync(Guid sessionId);
}
