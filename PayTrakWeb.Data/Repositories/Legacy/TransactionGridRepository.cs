using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy;

public sealed class TransactionGridRepository : ITransactionGridRepository
{
    private readonly string _connectionString;
    private readonly ILogger<TransactionGridRepository> _logger;

    public TransactionGridRepository(
        IConfiguration configuration,
        ILogger<TransactionGridRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<List<TransactionGridRecord>> RetrieveAllAsync(
        string tableName,
        int payGroupId,
        int componentTypeId,
        int calculationTypeId,
        DateTime wageFrom,
        DateTime wageTo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("USPGetSalaryDetailFixedAllEmployee", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@pTableName", tableName);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ComponentType", componentTypeId);
            command.Parameters.AddWithValue("@CalculationTypeId", calculationTypeId);
            command.Parameters.AddWithValue("@WageDateFrom", wageFrom);
            command.Parameters.AddWithValue("@WageDateTo", wageTo);

            await connection.OpenAsync(cancellationToken);
            return await LoadRecordsAsync(command, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Transaction grid retrieval failed for all employees. Table {TableName}, pay group {PayGroupId}, component type {ComponentTypeId}",
                tableName,
                payGroupId,
                componentTypeId);
            throw new DataAccessException("Unable to load transaction grid data.", ex);
        }
    }

    public async Task<List<TransactionGridRecord>> RetrieveSelectionAsync(
        string tableName,
        int payGroupId,
        int componentTypeId,
        DateTime wageFrom,
        DateTime wageTo,
        string employeeCodes,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("USPGetSalaryDetailVariable", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@pTableName", tableName);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ComponentType", componentTypeId);
            command.Parameters.AddWithValue("@EmpCode", employeeCodes);
            command.Parameters.AddWithValue("@WageDateFrom", wageFrom);
            command.Parameters.AddWithValue("@WageDateTo", wageTo);

            await connection.OpenAsync(cancellationToken);
            return await LoadRecordsAsync(command, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Transaction grid retrieval failed for selected employees. Table {TableName}, pay group {PayGroupId}, component type {ComponentTypeId}",
                tableName,
                payGroupId,
                componentTypeId);
            throw new DataAccessException("Unable to load transaction grid data.", ex);
        }
    }

    private static async Task<List<TransactionGridRecord>> LoadRecordsAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        var records = new List<TransactionGridRecord>();

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < reader.FieldCount; index++)
            {
                var columnName = reader.GetName(index);
                values[columnName] = reader.IsDBNull(index) ? null : reader.GetValue(index);
            }

            records.Add(new TransactionGridRecord
            {
                Values = values
            });
        }

        return records;
    }
}
