using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class ViewSalaryDataRepository : IViewSalaryDataRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ViewSalaryDataRepository> _logger;

    public ViewSalaryDataRepository(
        IConfiguration configuration,
        ILogger<ViewSalaryDataRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<DataTable> GetSharedSalaryDataAsync(
        int payGroupId,
        string employeeCode,
        int wageYear,
        string wageMonthCode,
        int calculationTypeId,
        int componentTypeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand("USP_GetViewSalaryData", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmpCode", employeeCode);
            command.Parameters.AddWithValue("@Year", wageYear.ToString());
            command.Parameters.AddWithValue("@Month", wageMonthCode);
            command.Parameters.AddWithValue("@CalculationTypeId", calculationTypeId);
            command.Parameters.AddWithValue("@ComponentType", componentTypeId);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Shared salary-data retrieval failed for pay group {PayGroupId}, employee {EmployeeCode}, year {Year}, month {Month}, calculation type {CalculationTypeId}, component type {ComponentTypeId}",
                payGroupId,
                employeeCode,
                wageYear,
                wageMonthCode,
                calculationTypeId,
                componentTypeId);
            throw new DataAccessException("Unable to load shared salary data.", ex);
        }
    }
}
