using PayTrakWeb.Data.Models.Common;

namespace PayTrakWeb.Data.Abstractions.Common;

public interface IEmployeeSearchRepository
{
    Task<IReadOnlyList<EmployeeFilterValueRecord>> GetFilterValuesAsync(
        string filterKey,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeSearchRecord>> SearchAsync(
        int payGroupId,
        string selectionMode,
        IReadOnlyCollection<string> employeeCodes,
        string? filterKey,
        string? filterValue,
        string? searchText,
        bool activeOnly,
        int? activeStatusId,
        CancellationToken cancellationToken = default);
}
