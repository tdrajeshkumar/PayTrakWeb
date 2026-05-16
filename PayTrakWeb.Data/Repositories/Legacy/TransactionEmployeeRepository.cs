using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy;

public sealed class TransactionEmployeeRepository : ITransactionEmployeeRepository
{
    private readonly string _connectionString;
    private readonly ILogger<TransactionEmployeeRepository> _logger;

    public TransactionEmployeeRepository(
        IConfiguration configuration,
        ILogger<TransactionEmployeeRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<List<TransactionEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        string? searchText,
        CancellationToken cancellationToken = default)
    {
        var result = new List<TransactionEmployeeRecord>();

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("USPGetEmployeeDetail", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@PayGroup", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCodeName", searchText ?? string.Empty);
            command.Parameters.AddWithValue("@Notinempcode", string.Empty);

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new TransactionEmployeeRecord
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    EmployeeCode = reader["EmpCode"]?.ToString() ?? string.Empty,
                    EmployeeName = reader["Name"]?.ToString() ?? string.Empty,
                    IsSelected = false
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for the selected pay group.", ex);
        }
    }
}
