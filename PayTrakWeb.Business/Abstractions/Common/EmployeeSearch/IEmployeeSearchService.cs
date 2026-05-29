using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;

public interface IEmployeeSearchService
{
    IReadOnlyList<EmployeeFilterOption> GetFilterOptions();

    Task<IReadOnlyList<EmployeeFilterValue>> GetFilterValuesAsync(
        string? filterKey,
        CancellationToken cancellationToken = default);

    Task<EmployeeSearchResult> SearchAsync(
        EmployeeSearchRequest request,
        CancellationToken cancellationToken = default);
}
