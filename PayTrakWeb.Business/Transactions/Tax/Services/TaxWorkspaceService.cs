using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Transactions.Tax.Contracts;
using PayTrakWeb.Business.Transactions.Tax.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Transactions.Tax.Services;

public sealed class TaxWorkspaceService : ITaxWorkspaceService
{
    private readonly ITaxWorkspaceRepository _repository;
    private readonly IEmployeeLookupService _employeeLookupService;

    public TaxWorkspaceService(
        ITaxWorkspaceRepository repository,
        IEmployeeLookupService employeeLookupService)
    {
        _repository = repository;
        _employeeLookupService = employeeLookupService;
    }

    public async Task<IReadOnlyList<TaxWorkspaceEmployee>> GetEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        EnsurePayGroup(payGroupId);
        return (await _employeeLookupService.SearchAsync(payGroupId, activeOnly: true, cancellationToken: cancellationToken).ConfigureAwait(false))
            .Select(employee => new TaxWorkspaceEmployee
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                EmployeeName = employee.EmployeeName
            })
            .ToList();
    }

    public async Task<TaxWorkspaceEmployee> ValidateEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default)
    {
        EnsurePayGroup(payGroupId);
        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new AppException("Select or enter an employee.");
        }

        var employee = await _employeeLookupService.GetByCodeAsync(
            payGroupId,
            employeeCode.Trim(),
            activeOnly: true,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        if (employee is null)
        {
            throw new AppException("Employee was not found in the selected pay group.");
        }

        return new TaxWorkspaceEmployee
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName
        };
    }

    public async Task<TaxEntryWorkspace> GetTaxEntryAsync(
        int payGroupId,
        string employeeCode,
        int financialYear,
        CancellationToken cancellationToken = default)
    {
        ValidateFinancialYear(financialYear);
        var employee = await ValidateEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
        var (financialYearFrom, financialYearTo) = GetFinancialYearRange(financialYear);
        var components = await _repository.GetTaxEntryComponentsAsync(cancellationToken).ConfigureAwait(false);
        var record = await _repository.GetTaxEntryAsync(
            payGroupId,
            employee.EmployeeCode,
            financialYearFrom,
            financialYearTo,
            cancellationToken).ConfigureAwait(false);

        var values = components
            .Select(component => new TaxEntryComponentValue
            {
                ColumnKey = component.ColumnKey,
                ComponentName = component.HeaderText,
                DisplayOrder = component.DisplayOrder,
                DeclaredAmount = record.DeclaredValues.TryGetValue(component.ColumnKey, out var declared) ? declared : 0m,
                ProofAmount = record.ProofValues.TryGetValue(component.ColumnKey, out var proof) ? proof : 0m
            })
            .ToList();

        return new TaxEntryWorkspace
        {
            PayGroupId = payGroupId,
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName,
            FinancialYear = financialYear,
            TdsLocation = record.TdsLocation,
            Components = values
        };
    }

    public async Task<IReadOnlyList<TaxTdsLocation>> GetTdsLocationsAsync(CancellationToken cancellationToken = default)
    {
        return (await _repository.GetTdsLocationsAsync(cancellationToken).ConfigureAwait(false))
            .Select(location => new TaxTdsLocation
            {
                Id = location.Id,
                Name = location.Name,
                ShortName = location.ShortName
            })
            .ToList();
    }

    public async Task SaveTaxEntryAsync(TaxEntrySaveRequest request, CancellationToken cancellationToken = default)
    {
        ValidateFinancialYear(request.FinancialYear);
        var employee = await ValidateEmployeeAsync(request.PayGroupId, request.EmployeeCode, cancellationToken).ConfigureAwait(false);
        var (financialYearFrom, financialYearTo) = GetFinancialYearRange(request.FinancialYear);
        var componentMetadata = await _repository.GetTaxEntryComponentsAsync(cancellationToken).ConfigureAwait(false);
        var allowedColumns = new HashSet<string>(componentMetadata.Select(item => item.ColumnKey), StringComparer.OrdinalIgnoreCase);

        var declaredValues = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        var proofValues = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        foreach (var component in request.Components)
        {
            if (string.IsNullOrWhiteSpace(component.ColumnKey) || !allowedColumns.Contains(component.ColumnKey))
            {
                continue;
            }

            if (component.DeclaredAmount < 0 || component.ProofAmount < 0)
            {
                throw new AppException("Tax declaration and proof values cannot be negative.");
            }

            declaredValues[component.ColumnKey] = component.DeclaredAmount;
            proofValues[component.ColumnKey] = component.ProofAmount;
        }

        await _repository.SaveTaxEntryAsync(new TaxEntryWorkspaceRecord
        {
            EmployeeCode = employee.EmployeeCode,
            PayGroupId = request.PayGroupId,
            FinancialYearFrom = financialYearFrom,
            FinancialYearTo = financialYearTo,
            TdsLocation = request.TdsLocation.Trim(),
            DeclaredValues = declaredValues,
            ProofValues = proofValues
        }, cancellationToken).ConfigureAwait(false);
    }

    private static void EnsurePayGroup(int payGroupId)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Select a pay group.");
        }
    }

    private static void ValidateFinancialYear(int financialYear)
    {
        if (financialYear < 2000 || financialYear > 2100)
        {
            throw new AppException("Select a valid financial year.");
        }
    }

    private static (DateTime From, DateTime To) GetFinancialYearRange(int financialYear)
    {
        var from = new DateTime(financialYear, 4, 1);
        return (from, from.AddYears(1).AddDays(-1));
    }
}
