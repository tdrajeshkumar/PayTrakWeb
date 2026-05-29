using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface IEmployeeLookupService
{
    Task<IReadOnlyList<EmployeeLookupDto>> SearchAsync(
        int payGroupId,
        string? searchText = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);

    Task<EmployeeLookupDto?> GetByCodeAsync(
        int payGroupId,
        string employeeCode,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);
}
