using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface ISlabRepository
{
    Task<IReadOnlyList<LookupItemModel>> GetPtLocationsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LookupItemModel>> GetSlabTypesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SlabSearchModel>> SearchSlabsAsync(string? searchText, CancellationToken cancellationToken = default);
    Task<SlabMasterModel?> GetSlabByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<SlabMasterModel?> GetSlabByShortNameAsync(string shortName, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(SlabMasterModel slab, CancellationToken cancellationToken = default);
}
