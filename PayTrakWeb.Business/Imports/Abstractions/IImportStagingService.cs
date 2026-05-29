namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportStagingService
{
    Task StageAsync(Guid sessionId, IReadOnlyCollection<Models.ImportStageRow> rows, CancellationToken cancellationToken = default);

    Task ClearStageAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Models.ImportStageRow>> GetRowsAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
