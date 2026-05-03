using System.Data;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IEmployeeRepository employeeRepository, ILogger<EmployeeService> logger)
    {
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetEmployeesAsync(CancellationToken cancellationToken = default)
    {
        var table = await _employeeRepository.GetEmployeesAsync(cancellationToken);
        var employees = table.AsEnumerable()
            .Select(row => new EmployeeDto
            {
                Id = row.Field<int>("Id"),
                EmployeeCode = row.Field<string>("EmployeeCode") ?? string.Empty,
                Name = row.Field<string>("Name") ?? string.Empty,
                Department = row.Field<string>("Department") ?? string.Empty,
                Status = row.Field<string>("Status") ?? string.Empty
            })
            .ToList();

        _logger.LogInformation("EmployeeService mapped {EmployeeCount} employees.", employees.Count);
        return employees;
    }
}
