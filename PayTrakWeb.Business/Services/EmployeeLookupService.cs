using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Business.Services;

public sealed class EmployeeLookupService : IEmployeeLookupService
{
    private readonly IEmployeeLookupRepository _repository;

    public EmployeeLookupService(IEmployeeLookupRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EmployeeLookupDto>> SearchAsync(
        int payGroupId,
        string? searchText = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);

        return (await _repository.SearchAsync(payGroupId, searchText, activeOnly, cancellationToken).ConfigureAwait(false))
            .Select(Map)
            .ToList();
    }

    public async Task<EmployeeLookupDto?> GetByCodeAsync(
        int payGroupId,
        string employeeCode,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new AppException("Employee code is required.");
        }

        var employee = await _repository.GetByCodeAsync(
            payGroupId,
            employeeCode.Trim(),
            activeOnly,
            cancellationToken).ConfigureAwait(false);

        return employee is null ? null : Map(employee);
    }

    private static void EnsurePayGroupSelected(int payGroupId)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Select a pay group before loading employees.");
        }
    }

    private static EmployeeLookupDto Map(EmployeeLookupRecord record)
    {
        return new EmployeeLookupDto
        {
            Id = record.Id,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName
        };
    }
}
