using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeGridDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EmployeeLookupDto> GetEmployeeMasterLookupsAsync(CancellationToken cancellationToken = default);
    Task<OperationResultDto> SaveAsync(EmployeeSaveRequestDto dto, CancellationToken cancellationToken = default);
}
