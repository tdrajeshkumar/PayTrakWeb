using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface ISlabService
{
    Task<SlabDto> BuildInitialModelAsync(CancellationToken cancellationToken = default);
    Task<SlabDto> GetByShortNameAsync(string shortName, CancellationToken cancellationToken = default);
    IReadOnlyList<string> Validate(SlabDto dto);
    Task<bool> SaveAsync(SlabDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SlabSearchDto>> GetAllRecordsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SlabSearchDto>> SearchRecordsAsync(string searchText, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LookupItemDto>> GetSlabTypesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SlabSearchResultDto>> SearchAsync(string? shortName, CancellationToken cancellationToken = default);
    Task<SlabDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(SlabSaveRequestDto request, CancellationToken cancellationToken = default);
}
