using System.Data;

namespace PayTrakWeb.Data.Abstractions;

public interface IEmployeeRepository
{
    Task<DataTable> GetEmployeesAsync(CancellationToken cancellationToken = default);
}
