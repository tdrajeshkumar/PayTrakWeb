using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Services.Common.EmployeeSearch;

public sealed class EmployeeSearchService : IEmployeeSearchService
{
    private readonly IEmployeeFilterProvider _filterProvider;
    private readonly IEmployeeScopeResolver _scopeResolver;

    public EmployeeSearchService(
        IEmployeeFilterProvider filterProvider,
        IEmployeeScopeResolver scopeResolver)
    {
        _filterProvider = filterProvider;
        _scopeResolver = scopeResolver;
    }

    public IReadOnlyList<EmployeeFilterOption> GetFilterOptions()
    {
        return _filterProvider.GetFilterOptions();
    }

    public Task<IReadOnlyList<EmployeeFilterValue>> GetFilterValuesAsync(
        string? filterKey,
        CancellationToken cancellationToken = default)
    {
        return _filterProvider.GetFilterValuesAsync(filterKey, cancellationToken);
    }

    public Task<EmployeeSearchResult> SearchAsync(
        EmployeeSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        return _scopeResolver.ResolveAsync(request, cancellationToken);
    }
}
