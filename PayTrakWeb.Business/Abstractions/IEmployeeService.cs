using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeGridDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EmployeeDto?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default);
    Task<EmployeeMasterLookupsDto> GetEmployeeMasterLookupsAsync(CancellationToken cancellationToken = default);
    Task<OperationResultDto> SaveAsync(EmployeeSaveRequestDto dto, CancellationToken cancellationToken = default);
}
