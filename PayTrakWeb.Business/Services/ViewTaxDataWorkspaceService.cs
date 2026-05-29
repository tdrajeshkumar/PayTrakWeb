using System.Data;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class ViewTaxDataWorkspaceService : IViewTaxDataWorkspaceService
{
    private readonly IViewTaxDataRepository _repository;
    private readonly IEmployeeLookupService _employeeLookupService;

    public ViewTaxDataWorkspaceService(
        IViewTaxDataRepository repository,
        IEmployeeLookupService employeeLookupService)
    {
        _repository = repository;
        _employeeLookupService = employeeLookupService;
    }

    public async Task<IReadOnlyList<(string EmployeeCode, string EmployeeName)>> LoadEmployeesAsync(
        int payGroupId,
        bool showInactive,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroup(payGroupId);

        return (await _repository.GetEmployeesAsync(payGroupId, showInactive, cancellationToken).ConfigureAwait(false))
            .Select(item => (item.EmployeeCode, item.EmployeeName))
            .ToList();
    }

    public async Task<ViewTaxDataSharedGridDto> LoadSharedGridAsync(
        int payGroupId,
        string employeeCode,
        int wageMonth,
        int wageYear,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroup(payGroupId);

        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new AppException("Select one employee before loading tax data.");
        }

        if (wageMonth is < 1 or > 12)
        {
            throw new AppException("Select a valid month before loading tax data.");
        }

        if (wageYear is < 2000 or > 2100)
        {
            throw new AppException("Select a valid year before loading tax data.");
        }

        var employee = await _employeeLookupService
            .GetByCodeAsync(payGroupId, employeeCode.Trim(), activeOnly: false, cancellationToken)
            .ConfigureAwait(false);

        if (employee is null)
        {
            throw new AppException("The selected employee is not available in the selected pay group.");
        }

        var monthCode = new DateTime(2000, wageMonth, 1).ToString("MMM").ToUpperInvariant();
        var table = await _repository.GetSharedTaxDataAsync(employee.EmployeeCode, wageYear, monthCode, cancellationToken).ConfigureAwait(false);

        return new ViewTaxDataSharedGridDto
        {
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName,
            Rows = table.Rows.Cast<DataRow>().Select(MapRow).ToList()
        };
    }

    private static ViewTaxDataSharedGridRowDto MapRow(DataRow row)
    {
        return new ViewTaxDataSharedGridRowDto
        {
            ShortName = row.Table.Columns.Contains("ShortName") ? Convert.ToString(row["ShortName"])?.Trim() ?? string.Empty : string.Empty,
            Description = row.Table.Columns.Contains("DESC") ? Convert.ToString(row["DESC"])?.Trim() ?? string.Empty : string.Empty,
            Amount = row.Table.Columns.Contains("Amount") && row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0m
        };
    }

    private static void EnsurePayGroup(int payGroupId)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Select a pay group before loading tax data.");
        }
    }
}
