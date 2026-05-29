namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public interface IAdjustmentImportStagingService
{
    Task<AdjustmentImports.Models.AdjustmentImportStageResult> StageAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);
}
