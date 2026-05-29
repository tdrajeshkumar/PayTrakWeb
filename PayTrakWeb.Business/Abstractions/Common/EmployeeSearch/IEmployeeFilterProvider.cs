using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;

public interface IEmployeeFilterProvider
{
    IReadOnlyList<EmployeeFilterOption> GetFilterOptions();

    Task<IReadOnlyList<EmployeeFilterValue>> GetFilterValuesAsync(
        string? filterKey,
        CancellationToken cancellationToken = default);
}
