using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;

public interface IEmployeeScopeResolver
{
    Task<EmployeeSearchResult> ResolveAsync(
        EmployeeSearchRequest request,
        CancellationToken cancellationToken = default);
}
