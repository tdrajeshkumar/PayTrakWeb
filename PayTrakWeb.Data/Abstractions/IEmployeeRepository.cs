using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<EmployeeGridModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EmployeeLookupModel> GetEmployeeMasterLookupsAsync(CancellationToken cancellationToken = default);
    Task<bool> EmployeeCodeExistsAsync(string employeeCode, int currentEmployeeId, CancellationToken cancellationToken = default);
    Task<int> SaveAsync(EmployeeModel model, CancellationToken cancellationToken = default);
}
