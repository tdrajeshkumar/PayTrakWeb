using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models.Transactions;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy;

public sealed class AdjustmentRepository : IAdjustmentRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AdjustmentRepository> _logger;

    public AdjustmentRepository(
        IConfiguration configuration,
        ILogger<AdjustmentRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<List<TransactionGridRecord>> RetrieveAsync(
        int payGroupId,
        DateTime wageFrom,
        DateTime wageTo,
        int componentTypeId,
        string employeeCodes,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = new List<TransactionGridRecord>();

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            var normalizedEmployeeCodes = string.IsNullOrWhiteSpace(employeeCodes)
                ? await LoadPayGroupEmployeeCodesAsync(connection, payGroupId, cancellationToken).ConfigureAwait(false)
                : employeeCodes;

            await using var command = new SqlCommand("SalaryAdjustmentView", connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
            };

            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@WageDateFrom", wageFrom);
            command.Parameters.AddWithValue("@WageDateTo", wageTo);
            command.Parameters.AddWithValue("@ComponentTypeId", componentTypeId);
            command.Parameters.AddWithValue("@EmpCode", normalizedEmployeeCodes);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < reader.FieldCount; i++)
                {
                    values[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }

                result.Add(new TransactionGridRecord
                {
                    Values = values
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Adjustment retrieval failed for pay group {PayGroupId}, component type {ComponentTypeId}, employee code filter {EmployeeCodes}",
                payGroupId,
                componentTypeId,
                employeeCodes);
            throw new DataAccessException("Unable to load adjustment transaction details.", ex);
        }
    }

    private static async Task<string> LoadPayGroupEmployeeCodesAsync(
        SqlConnection connection,
        int payGroupId,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           select E.EmpCode
                           from dbo.Employees E
                           where E.PayGroupId = @PayGroupId
                           order by E.EmpCode;
                           """;

        var employeeCodes = new List<string>();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var employeeCode = reader["EmpCode"]?.ToString()?.Trim();
            if (!string.IsNullOrWhiteSpace(employeeCode))
            {
                employeeCodes.Add(employeeCode);
            }
        }

        return string.Join(",", employeeCodes);
    }
}
