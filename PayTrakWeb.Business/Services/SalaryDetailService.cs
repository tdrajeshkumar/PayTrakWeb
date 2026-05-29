using System.Data;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.SalaryDetail;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Common.Models;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class SalaryDetailService : ISalaryDetailService
{
    private static readonly HashSet<string> ReservedColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "EmpCode",
        "Name",
        "EmpName",
        "EmployeeName",
        "Id"
    };

    private readonly ISalaryDetailRepository _repository;
    private readonly IPayrollModeResolver _modeResolver;
    private readonly ILogger<SalaryDetailService> _logger;

    public SalaryDetailService(
        ISalaryDetailRepository repository,
        IPayrollModeResolver modeResolver,
        ILogger<SalaryDetailService> logger)
    {
        _repository = repository;
        _modeResolver = modeResolver;
        _logger = logger;
    }

    public async Task<SalaryDetailLookupDto> GetLookupMastersAsync(SalaryProcessingMode mode, int? payGroupId = null, CancellationToken cancellationToken = default)
    {
        var configuration = ResolveMode(mode);

        try
        {
            var dataSet = await _repository.GetLookupMastersAsync(payGroupId, cancellationToken);
            var lookup = new SalaryDetailLookupDto
            {
                Mode = mode,
                Configuration = MapConfiguration(configuration)
            };

            if (dataSet.Tables.Count > 0)
            {
                lookup.PayGroups = dataSet.Tables[0].Rows.Cast<DataRow>()
                    .Select(row => new LookupItemDto
                    {
                        Id = row["Id"] == DBNull.Value ? 0 : Convert.ToInt32(row["Id"]),
                        Name = row["Name"]?.ToString() ?? string.Empty
                    })
                    .ToList();
            }

            if (payGroupId.HasValue && dataSet.Tables.Count > 1 && dataSet.Tables[1].Rows.Count > 0)
            {
                var row = dataSet.Tables[1].Rows[0];
                lookup.PayGroupId = row["Id"] == DBNull.Value ? 0 : Convert.ToInt32(row["Id"]);
                lookup.PayGroupDescription = row["Name"]?.ToString() ?? string.Empty;
                lookup.WageFrom = row["WageDateFrom"] == DBNull.Value ? null : Convert.ToDateTime(row["WageDateFrom"]);
                lookup.WageTo = row["WageDateTo"] == DBNull.Value ? null : Convert.ToDateTime(row["WageDateTo"]);
            }

            if (payGroupId.HasValue && payGroupId.Value > 0)
            {
                lookup.ComponentDefinitions = (await _repository.GetComponentDefinitionsAsync(
                    configuration,
                    payGroupId.Value,
                    cancellationToken)).ToList();
            }

            return lookup;
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Salary detail lookup mapping failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            throw;
        }
    }

    public async Task<SalaryDetailResultDto> GetSalaryDetailsAsync(SalaryDetailRequestDto request, CancellationToken cancellationToken = default)
    {
        var configuration = ResolveMode(request.Mode);
        ValidateRequest(request, configuration);

        try
        {
            var employeesTable = await _repository.GetEmployeesAsync(request.PayGroupId, cancellationToken);
            var employees = employeesTable.Rows.Cast<DataRow>().Select(MapEmployee).ToList();
            var selectedCodes = NormalizeEmployeeCodes(request.EmployeeCodes);
            ApplySelection(employees, selectedCodes);

            var result = new SalaryDetailResultDto
            {
                Employees = employees
            };

            if (!request.IsSelectedEmployeesOnly || selectedCodes.Count > 0)
            {
                var salaryTable = await _repository.GetSalaryDetailsAsync(
                    configuration,
                    request.PayGroupId,
                    request.IsSelectedEmployeesOnly ? string.Join(",", selectedCodes) : string.Empty,
                    request.WagePeriodFrom,
                    request.WagePeriodTo,
                    cancellationToken);

                result.SalaryDetails = salaryTable.Rows.Cast<DataRow>().Select(MapSalaryRow).ToList();
            }

            return result;
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Salary detail retrieval failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            throw;
        }
    }

    public async Task<SalaryDetailSearchResultDto> GetSearchContextAsync(SalaryProcessingMode mode, int payGroupId, CancellationToken cancellationToken = default)
    {
        var configuration = ResolveMode(mode);

        if (payGroupId <= 0)
        {
            throw new AppException("Pay group is required.");
        }

        try
        {
            var lookup = await GetLookupMastersAsync(mode, payGroupId, cancellationToken);
            var employeesTable = await _repository.GetEmployeesAsync(payGroupId, cancellationToken);

            return new SalaryDetailSearchResultDto
            {
                Configuration = MapConfiguration(configuration),
                PayGroupDescription = lookup.PayGroupDescription,
                WageFrom = lookup.WageFrom,
                WageTo = lookup.WageTo,
                ComponentDefinitions = lookup.ComponentDefinitions,
                Employees = employeesTable.Rows.Cast<DataRow>().Select(MapEmployee).ToList()
            };
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Salary detail search context failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            throw;
        }
    }

    public async Task<OperationResultDto> SaveSalaryDetailsAsync(SalaryDetailSaveRequestDto request, CancellationToken cancellationToken = default)
    {
        var configuration = ResolveMode(request.Mode);

        if (request.PayGroupId <= 0)
        {
            throw new AppException("Pay group is required.");
        }

        if (!configuration.PersistSelectionSeparately)
        {
            throw new AppException("Selection persistence is not enabled for this payroll mode.");
        }

        var employeeCodes = NormalizeEmployeeCodes(request.EmployeeCodes);
        if (employeeCodes.Count == 0)
        {
            throw new AppException("Please select at least one employee.");
        }

        try
        {
            await _repository.SaveEmployeesToProcessAsync(request.PayGroupId, employeeCodes, cancellationToken);
            return new OperationResultDto
            {
                Success = true,
                Message = $"{employeeCodes.Count} employee selection(s) saved successfully."
            };
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Salary detail save failed for mode {Mode} and pay group {PayGroupId}", request.Mode, request.PayGroupId);
            throw;
        }
    }

    public async Task<IReadOnlyList<SalaryDetailEmployeeDto>> GetSelectedEmployeesAsync(int payGroupId, SalaryProcessingMode mode, CancellationToken cancellationToken = default)
    {
        var configuration = ResolveMode(mode);

        if (payGroupId <= 0)
        {
            throw new AppException("Pay group is required.");
        }

        if (!configuration.EnableLoad)
        {
            throw new AppException("Load is not enabled for this payroll mode.");
        }

        try
        {
            var table = await _repository.LoadEmployeesToProcessAsync(payGroupId, cancellationToken);
            return table.Rows.Cast<DataRow>()
                .Select(row =>
                {
                    var employee = MapEmployee(row);
                    employee.Selected = true;
                    return employee;
                })
                .ToList();
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Salary detail saved employee mapping failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            throw;
        }
    }

    public async Task<OperationResultDto> ClearSelectedEmployeesAsync(int payGroupId, SalaryProcessingMode mode, CancellationToken cancellationToken = default)
    {
        var configuration = ResolveMode(mode);

        if (payGroupId <= 0)
        {
            throw new AppException("Pay group is required.");
        }

        if (!configuration.PersistSelectionSeparately)
        {
            throw new AppException("Selection persistence is not enabled for this payroll mode.");
        }

        try
        {
            await _repository.SaveEmployeesToProcessAsync(payGroupId, Array.Empty<string>(), cancellationToken);
            return new OperationResultDto
            {
                Success = true,
                Message = "Saved employee selections cleared successfully."
            };
        }
        catch (Exception ex) when (ex is not AppException)
        {
            _logger.LogError(ex, "Salary detail clear failed for mode {Mode} and pay group {PayGroupId}", mode, payGroupId);
            throw;
        }
    }

    private void ValidateRequest(SalaryDetailRequestDto request, PayrollModeConfiguration configuration)
    {
        if (request.PayGroupId <= 0)
        {
            throw new AppException("Pay group is required.");
        }

        if (request.WagePeriodFrom == default || request.WagePeriodTo == default)
        {
            throw new AppException("Wage period is required.");
        }

        if (request.WagePeriodFrom.Date > request.WagePeriodTo.Date)
        {
            throw new AppException("Wage period from date cannot exceed to date.");
        }

        if (request.IsSelectedEmployeesOnly && !configuration.AllowSelection)
        {
            throw new AppException("Selection mode is not enabled for this payroll mode.");
        }

        if (request.IsSelectedEmployeesOnly && configuration.IsSelectionMandatory && NormalizeEmployeeCodes(request.EmployeeCodes).Count == 0)
        {
            throw new AppException("Please select at least one employee.");
        }
    }

    private PayrollModeConfiguration ResolveMode(SalaryProcessingMode mode)
    {
        return _modeResolver.Resolve(mode);
    }

    private static SalaryDetailModeConfigDto MapConfiguration(PayrollModeConfiguration configuration)
    {
        return new SalaryDetailModeConfigDto
        {
            AllowSelection = configuration.AllowSelection,
            IsSelectionMandatory = configuration.IsSelectionMandatory,
            EnableLoad = configuration.EnableLoad,
            PersistSelectionSeparately = configuration.PersistSelectionSeparately,
            AllowNegative = configuration.AllowNegative,
            EnableValueEditing = configuration.EnableValueEditing,
            EnableBulkPaste = configuration.EnableBulkPaste,
            GridMode = configuration.GridMode
        };
    }

    private static void ApplySelection(IEnumerable<SalaryDetailEmployeeDto> employees, IReadOnlyCollection<string> selectedCodes)
    {
        if (selectedCodes.Count == 0)
        {
            return;
        }

        var selectedSet = new HashSet<string>(selectedCodes, StringComparer.OrdinalIgnoreCase);
        foreach (var employee in employees)
        {
            employee.Selected = selectedSet.Contains(employee.EmpCode);
        }
    }

    private static List<string> NormalizeEmployeeCodes(IEnumerable<string>? employeeCodes)
    {
        return (employeeCodes ?? [])
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static SalaryDetailEmployeeDto MapEmployee(DataRow row)
    {
        return new SalaryDetailEmployeeDto
        {
            EmpCode = row["EmpCode"]?.ToString() ?? string.Empty,
            Name = GetEmployeeName(row)
        };
    }

    private static SalaryDetailGridDto MapSalaryRow(DataRow row)
    {
        var result = new SalaryDetailGridDto
        {
            EmpCode = row["EmpCode"]?.ToString() ?? string.Empty,
            EmployeeName = GetEmployeeName(row)
        };

        foreach (DataColumn column in row.Table.Columns)
        {
            if (ReservedColumns.Contains(column.ColumnName))
            {
                continue;
            }

            result.Components[column.ColumnName] = ToNullableDecimal(row[column]);
        }

        return result;
    }

    private static string GetEmployeeName(DataRow row)
    {
        if (row.Table.Columns.Contains("Name") && row["Name"] != DBNull.Value)
        {
            return row["Name"]?.ToString() ?? string.Empty;
        }

        if (row.Table.Columns.Contains("EmpName") && row["EmpName"] != DBNull.Value)
        {
            return row["EmpName"]?.ToString() ?? string.Empty;
        }

        if (row.Table.Columns.Contains("EmployeeName") && row["EmployeeName"] != DBNull.Value)
        {
            return row["EmployeeName"]?.ToString() ?? string.Empty;
        }

        return string.Empty;
    }

    private static decimal? ToNullableDecimal(object value)
    {
        if (value == DBNull.Value || value is null)
        {
            return null;
        }

        try
        {
            return Convert.ToDecimal(value);
        }
        catch
        {
            return null;
        }
    }
}
