using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public interface IAdjustmentComponentMetadataProvider
{
    Task<IReadOnlyList<AdjustmentComponentMetadata>> GetComponentsAsync(
        AdjustmentImportContext context,
        CancellationToken cancellationToken = default);
}
