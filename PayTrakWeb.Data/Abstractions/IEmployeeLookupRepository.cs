using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface IEmployeeLookupRepository
{
    Task<IReadOnlyList<EmployeeLookupRecord>> SearchAsync(
        int payGroupId,
        string? searchText = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);

    Task<EmployeeLookupRecord?> GetByCodeAsync(
        int payGroupId,
        string employeeCode,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);
}
