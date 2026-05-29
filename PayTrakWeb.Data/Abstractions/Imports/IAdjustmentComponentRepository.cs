using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IAdjustmentComponentRepository
{
    Task<IReadOnlyList<AdjustmentComponentMetadataRecord>> GetComponentsAsync(
        int payGroupId,
        int componentTypeId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlySet<string>> GetComponentCatalogAsync(
        int componentTypeId,
        CancellationToken cancellationToken = default);
}
