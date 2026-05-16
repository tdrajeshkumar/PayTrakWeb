using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy;

public sealed class TransactionSelectionRepository : ITransactionSelectionRepository
{
    private const string ProcessTableName = "EmpToProcess";

    private readonly string _connectionString;
    private readonly ILogger<TransactionSelectionRepository> _logger;

    public TransactionSelectionRepository(
        IConfiguration configuration,
        ILogger<TransactionSelectionRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task SaveAsync(
        TransactionSelectionSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                await using (var deleteCommand = new SqlCommand(
                    $"delete from {ProcessTableName} where PayGroupId = @PayGroupId",
                    connection,
                    (SqlTransaction)transaction))
                {
                    deleteCommand.Parameters.AddWithValue("@PayGroupId", request.PayGroupId);
                    await deleteCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                foreach (var employeeCode in request.EmployeeCodes)
                {
                    await using var insertCommand = new SqlCommand(
                        $"insert into {ProcessTableName} (PayGroupId, EmpCode) values (@PayGroupId, @EmpCode)",
                        connection,
                        (SqlTransaction)transaction);

                    insertCommand.Parameters.AddWithValue("@PayGroupId", request.PayGroupId);
                    insertCommand.Parameters.AddWithValue("@EmpCode", employeeCode);
                    await insertCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(
                    ex,
                    "Transaction selection save failed for module {ModuleType} and pay group {PayGroupId}",
                    request.ModuleType,
                    request.PayGroupId);
                throw;
            }
        }
        catch (Exception ex) when (ex is not DataAccessException)
        {
            _logger.LogError(
                ex,
                "Transaction selection persistence failed for module {ModuleType} and pay group {PayGroupId}",
                request.ModuleType,
                request.PayGroupId);
            throw new DataAccessException("Unable to save selected employees.", ex);
        }
    }

    public async Task<List<TransactionEmployeeRecord>> LoadAsync(
        TransactionSelectionLoadRequest request,
        CancellationToken cancellationToken = default)
    {
        const string query = """
                             select
                                 e.Id,
                                 p.EmpCode,
                                 e.Name
                             from EmpToProcess p
                             inner join Employees e
                                 on e.EmpCode = p.EmpCode
                                and e.PayGroupId = p.PayGroupId
                             where p.PayGroupId = @PayGroupId
                             order by p.EmpCode;
                             """;

        try
        {
            var result = new List<TransactionEmployeeRecord>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PayGroupId", request.PayGroupId);

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new TransactionEmployeeRecord
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    EmployeeCode = reader["EmpCode"]?.ToString() ?? string.Empty,
                    EmployeeName = reader["Name"]?.ToString() ?? string.Empty,
                    IsSelected = true
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Transaction selection load failed for module {ModuleType} and pay group {PayGroupId}",
                request.ModuleType,
                request.PayGroupId);
            throw new DataAccessException("Unable to load saved employee selections.", ex);
        }
    }

    public async Task ClearAsync(
        TransactionSelectionLoadRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(
                $"delete from {ProcessTableName} where PayGroupId = @PayGroupId",
                connection);
            command.Parameters.AddWithValue("@PayGroupId", request.PayGroupId);

            await connection.OpenAsync(cancellationToken);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Transaction selection clear failed for module {ModuleType} and pay group {PayGroupId}",
                request.ModuleType,
                request.PayGroupId);
            throw new DataAccessException("Unable to clear saved employee selections.", ex);
        }
    }
}
