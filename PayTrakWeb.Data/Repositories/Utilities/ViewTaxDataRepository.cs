using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class ViewTaxDataRepository : IViewTaxDataRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ViewTaxDataRepository> _logger;

    public ViewTaxDataRepository(
        IConfiguration configuration,
        ILogger<ViewTaxDataRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ViewTaxDataEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        bool showInactive,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  EmpCode,
                                  ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                           from dbo.Employees
                           where PayGroupId = @PayGroupId
                             and isnull(ActiveStatusId, 0) = @ActiveStatusId
                           order by EmpCode;
                           """;

        try
        {
            var rows = new List<ViewTaxDataEmployeeRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ActiveStatusId", showInactive ? 2 : 1);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new ViewTaxDataEmployeeRecord
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "View Tax Data employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for View Tax Data.", ex);
        }
    }

    public async Task<DataTable> GetSharedTaxDataAsync(
        string employeeCode,
        int wageYear,
        string wageMonthCode,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            await using var command = new SqlCommand("GetViewTaxData", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@EmpCode", employeeCode);
            command.Parameters.AddWithValue("@Year", wageYear.ToString());
            command.Parameters.AddWithValue("@Month", wageMonthCode);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "View Tax Data retrieval failed for employee {EmployeeCode}, year {Year}, month {Month}",
                employeeCode,
                wageYear,
                wageMonthCode);
            throw new DataAccessException("Unable to load shared tax data.", ex);
        }
    }
}
