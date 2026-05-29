using System.Data;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class ViewSalaryDataWorkspaceService : IViewSalaryDataWorkspaceService
{
    private readonly IViewSalaryDataRepository _repository;
    private readonly ILogger<ViewSalaryDataWorkspaceService> _logger;

    public ViewSalaryDataWorkspaceService(
        IViewSalaryDataRepository repository,
        ILogger<ViewSalaryDataWorkspaceService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ViewSalaryDataSharedGridDto> LoadSharedGridAsync(
        int payGroupId,
        string employeeCode,
        int wageYear,
        string wageMonthCode,
        int calculationTypeId,
        int componentTypeId,
        CancellationToken cancellationToken = default)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Select a pay group before loading salary data.");
        }

        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            throw new AppException("Select an employee before loading salary data.");
        }

        if (string.IsNullOrWhiteSpace(wageMonthCode))
        {
            throw new AppException("Select a valid month before loading salary data.");
        }

        var table = await _repository.GetSharedSalaryDataAsync(
            payGroupId,
            employeeCode.Trim(),
            wageYear,
            wageMonthCode.Trim().ToUpperInvariant(),
            calculationTypeId,
            componentTypeId,
            cancellationToken).ConfigureAwait(false);

        return new ViewSalaryDataSharedGridDto
        {
            Rows = table.Rows.Cast<DataRow>()
                .Select(MapRow)
                .ToList()
        };
    }

    private ViewSalaryDataSharedGridRowDto MapRow(DataRow row)
    {
        try
        {
            return new ViewSalaryDataSharedGridRowDto
            {
                Id = row["Id"] == DBNull.Value ? 0 : Convert.ToInt32(row["Id"]),
                ShortName = row["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                Actual = GetDecimal(row, "ACTUAL"),
                Earned = GetDecimal(row, "EARNED"),
                Lop = GetDecimal(row, "LOP"),
                Arrears = GetDecimal(row, "ARREARS"),
                Adjustments = GetDecimal(row, "ADJUSTMENTS"),
                ArrAdj = GetDecimal(row, "ARRADJ")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Shared salary-data row mapping failed.");
            throw new AppException("Unable to map shared salary data.");
        }
    }

    private static decimal GetDecimal(DataRow row, string columnName)
    {
        return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
            ? Convert.ToDecimal(row[columnName])
            : 0m;
    }
}
