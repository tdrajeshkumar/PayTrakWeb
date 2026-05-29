using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class UtilitiesTaxRegisterRepository : IUtilitiesTaxRegisterRepository
{
    private readonly string _connectionString;
    private readonly ILogger<UtilitiesTaxRegisterRepository> _logger;

    public UtilitiesTaxRegisterRepository(
        IConfiguration configuration,
        ILogger<UtilitiesTaxRegisterRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<TabularDataRecord> GetTaxRegisterAsync(
        string employeeCodesCsv,
        int payGroupId,
        DateTime wagePeriodStartDate,
        DateTime wagePeriodEndDate,
        int wageYear,
        int employeeStatus,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("TaxRegisterReport", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@EmpCode", employeeCodesCsv);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@WagePeriodStartDate", wagePeriodStartDate);
            command.Parameters.AddWithValue("@WagePeriodEndDate", wagePeriodEndDate);
            command.Parameters.AddWithValue("@Year", wageYear);
            command.Parameters.AddWithValue("@EmployeeStatus", employeeStatus);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            var columns = Enumerable.Range(0, reader.FieldCount)
                .Select(reader.GetName)
                .ToList();

            var rows = new List<IReadOnlyDictionary<string, string>>();
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var column in columns)
                {
                    var value = reader[column];
                    row[column] = value == DBNull.Value ? string.Empty : Convert.ToString(value)?.Trim() ?? string.Empty;
                }

                rows.Add(row);
            }

            return new TabularDataRecord
            {
                Columns = columns,
                Rows = rows
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Register preview for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load Tax Register data.", ex);
        }
    }
}
