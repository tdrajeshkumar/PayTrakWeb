using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Transactions.Declarations.Contracts;
using PayTrakWeb.Business.Transactions.Declarations.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Transactions.Declarations.Services;

public sealed class DeclarationEntryService : IDeclarationEntryService
{
    private static readonly string[] MonthColumns = ["APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"];
    private readonly IDeclarationEntryRepository _repository;
    private readonly IEmployeeLookupService _employeeLookupService;

    public DeclarationEntryService(
        IDeclarationEntryRepository repository,
        IEmployeeLookupService employeeLookupService)
    {
        _repository = repository;
        _employeeLookupService = employeeLookupService;
    }

    public async Task<IReadOnlyList<DeclarationEmployee>> GetEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        return (await _employeeLookupService.SearchAsync(payGroupId, activeOnly: true, cancellationToken: cancellationToken).ConfigureAwait(false))
            .Select(Map)
            .ToList();
    }

    public async Task<DeclarationEmployee> ValidateEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default)
    {
        ValidatePayGroupAndEmployee(payGroupId, employeeCode);
        var employee = await _employeeLookupService.GetByCodeAsync(
            payGroupId,
            employeeCode.Trim(),
            activeOnly: true,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        if (employee is null)
        {
            throw new AppException("Employee was not found in the selected pay group.");
        }

        return Map(employee);
    }

    public async Task<IReadOnlyList<LicDetail>> GetLicDetailsAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default)
    {
        await ValidateEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
        return (await _repository.GetLicDetailsAsync(payGroupId, employeeCode.Trim(), cancellationToken).ConfigureAwait(false))
            .Select(Map)
            .ToList();
    }

    public async Task SaveLicDetailsAsync(LicDetailsSaveRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await ValidateEmployeeAsync(request.PayGroupId, request.EmployeeCode, cancellationToken).ConfigureAwait(false);
        var rows = request.Rows
            .Where(item => !string.IsNullOrWhiteSpace(item.PolicyNumber))
            .Select(item =>
            {
                ValidateLicRow(item);
                return new LicDetailRecord
                {
                    Id = item.Id,
                    EmployeeCode = employee.EmployeeCode,
                    EmployeeName = employee.EmployeeName,
                    PayGroupId = request.PayGroupId,
                    PolicyNumber = item.PolicyNumber.Trim(),
                    CommencementDate = item.CommencementDate,
                    MaturityDate = item.MaturityDate,
                    PremiumAmount = item.PremiumAmount,
                    SumAssuredValue = item.SumAssuredValue,
                    Monthly = item.Monthly,
                    Quarterly = item.Quarterly,
                    HalfYearly = item.HalfYearly,
                    Yearly = item.Yearly
                };
            })
            .ToList();

        if (rows.Count == 0)
        {
            throw new AppException("Add at least one LIC policy row before saving.");
        }

        await _repository.SaveLicDetailsAsync(rows, cancellationToken).ConfigureAwait(false);
    }

    public async Task<RentReceipt> GetRentReceiptAsync(
        int payGroupId,
        string employeeCode,
        int financialYear,
        CancellationToken cancellationToken = default)
    {
        ValidateFinancialYear(financialYear);
        await ValidateEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
        return Map(await _repository.GetRentReceiptAsync(payGroupId, employeeCode.Trim(), financialYear, cancellationToken).ConfigureAwait(false));
    }

    public async Task SaveRentReceiptAsync(RentReceipt receipt, CancellationToken cancellationToken = default)
    {
        ValidateFinancialYear(receipt.FinancialYear);
        var employee = await ValidateEmployeeAsync(receipt.PayGroupId, receipt.EmployeeCode, cancellationToken).ConfigureAwait(false);

        var record = new RentReceiptRecord
        {
            PayGroupId = receipt.PayGroupId,
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName,
            FinancialYear = receipt.FinancialYear,
            Declared = NormalizeMonths(receipt.Declared),
            Proof = NormalizeMonths(receipt.Proof)
        };

        await _repository.SaveRentReceiptAsync(record, cancellationToken).ConfigureAwait(false);
    }

    private static void ValidatePayGroupAndEmployee(int payGroupId, string employeeCode)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Select a pay group.");
        }

        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new AppException("Select or enter an employee.");
        }
    }

    private static void ValidateLicRow(LicDetail item)
    {
        if (string.IsNullOrWhiteSpace(item.PolicyNumber))
        {
            throw new AppException("LIC policy number is required.");
        }

        if (item.PremiumAmount < 0 || item.SumAssuredValue < 0)
        {
            throw new AppException("LIC amounts cannot be negative.");
        }

        if (item.CommencementDate.HasValue && item.MaturityDate.HasValue && item.MaturityDate.Value.Date < item.CommencementDate.Value.Date)
        {
            throw new AppException("LIC maturity date cannot be earlier than commencement date.");
        }
    }

    private static void ValidateFinancialYear(int financialYear)
    {
        if (financialYear < 2000 || financialYear > 2100)
        {
            throw new AppException("Select a valid financial year.");
        }
    }

    private static Dictionary<string, decimal> NormalizeMonths(IReadOnlyDictionary<string, decimal> source)
    {
        var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var month in MonthColumns)
        {
            var value = source.TryGetValue(month, out var amount) ? amount : 0;
            if (value < 0)
            {
                throw new AppException("Rent declaration/proof amounts cannot be negative.");
            }

            result[month] = value;
        }

        return result;
    }

    private static DeclarationEmployee Map(EmployeeLookupDto record)
    {
        return new DeclarationEmployee
        {
            Id = record.Id,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName
        };
    }

    private static LicDetail Map(LicDetailRecord record)
    {
        return new LicDetail
        {
            Id = record.Id,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName,
            PayGroupId = record.PayGroupId,
            PolicyNumber = record.PolicyNumber,
            CommencementDate = record.CommencementDate,
            MaturityDate = record.MaturityDate,
            PremiumAmount = record.PremiumAmount,
            SumAssuredValue = record.SumAssuredValue,
            Monthly = record.Monthly,
            Quarterly = record.Quarterly,
            HalfYearly = record.HalfYearly,
            Yearly = record.Yearly,
            IsProcessed = record.IsProcessed
        };
    }

    private static RentReceipt Map(RentReceiptRecord record)
    {
        return new RentReceipt
        {
            PayGroupId = record.PayGroupId,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName,
            FinancialYear = record.FinancialYear,
            Declared = record.Declared,
            Proof = record.Proof
        };
    }
}
