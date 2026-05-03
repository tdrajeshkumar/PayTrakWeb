using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> GetEmployeesAsync(CancellationToken cancellationToken = default);
}
