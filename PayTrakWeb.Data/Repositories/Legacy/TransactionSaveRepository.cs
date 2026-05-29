using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Repositories.Legacy;

public sealed class TransactionSaveRepository : ITransactionSaveRepository
{
    private static readonly Regex SafeIdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly string _connectionString;
    private readonly ILogger<TransactionSaveRepository> _logger;
    private readonly IOptions<TransactionTestingOptions> _testingOptions;

    public TransactionSaveRepository(
        IConfiguration configuration,
        ILogger<TransactionSaveRepository> logger,
        IOptions<TransactionTestingOptions> testingOptions)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
        _testingOptions = testingOptions;
    }

    public async Task<int> SaveVariableTransactionsAsync(
        string tableName,
        IReadOnlyCollection<TransactionPersistenceRow> rows,
        Guid operationId,
        CancellationToken cancellationToken = default)
    {
        if (rows.Count == 0)
        {
            return 0;
        }

        var safeTableName = QuoteIdentifier(tableName);

        try
        {
            var stopwatch = Stopwatch.StartNew();
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                var savedRows = 0;
                var processedRows = 0;

                foreach (var row in rows)
                {
                    if (row.Cells.Count == 0)
                    {
                        continue;
                    }

                    var exists = await RowExistsAsync(connection, (SqlTransaction)transaction, safeTableName, row, cancellationToken);
                    if (exists)
                    {
                        await UpdateRowAsync(connection, (SqlTransaction)transaction, safeTableName, row, cancellationToken);
                    }
                    else
                    {
                        await InsertRowAsync(connection, (SqlTransaction)transaction, safeTableName, row, cancellationToken);
                    }

                    savedRows++;
                    processedRows++;

                    if (_testingOptions.Value.ForceRollbackTestFailure && processedRows >= 3)
                    {
                        throw new InvalidOperationException("Forced rollback test failure.");
                    }
                }

                await transaction.CommitAsync(cancellationToken);
                stopwatch.Stop();
                _logger.LogInformation(
                    "Transaction save SQL batch completed OperationId={OperationId} TableName={TableName} RowCount={RowCount} SqlDurationMs={SqlDurationMs}",
                    operationId,
                    tableName,
                    savedRows,
                    stopwatch.ElapsedMilliseconds);
                return savedRows;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                stopwatch.Stop();
                _logger.LogWarning(
                    ex,
                    "Transaction save SQL batch rolled back OperationId={OperationId} TableName={TableName} RequestedRowCount={RequestedRowCount} SqlDurationMs={SqlDurationMs}",
                    operationId,
                    tableName,
                    rows.Count,
                    stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
        catch (Exception ex) when (ex is not DataAccessException)
        {
            _logger.LogError(ex, "Transaction save batch failed for table {TableName} OperationId={OperationId}", tableName, operationId);
            throw new DataAccessException("Unable to save transaction rows.", ex);
        }
    }

    private static async Task<bool> RowExistsAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string safeTableName,
        TransactionPersistenceRow row,
        CancellationToken cancellationToken)
    {
        var sql = $"""
                   select count(1)
                   from {safeTableName}
                   where EmpCode = @EmpCode
                     and PayGroupId = @PayGroupId
                     and WageDateFrom = @WageDateFrom
                     and WageDateTo = @WageDateTo;
                   """;

        await using var command = new SqlCommand(sql, connection, transaction);
        AddRowKeyParameters(command, row);
        var count = (int)(await command.ExecuteScalarAsync(cancellationToken) ?? 0);
        return count > 0;
    }

    private static async Task UpdateRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string safeTableName,
        TransactionPersistenceRow row,
        CancellationToken cancellationToken)
    {
        var setClauses = new List<string>();
        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };

        for (var index = 0; index < row.Cells.Count; index++)
        {
            var cell = row.Cells[index];
            var safeColumn = QuoteIdentifier(cell.ColumnKey);
            var parameterName = $"@Value{index}";
            setClauses.Add($"{safeColumn} = {parameterName}");
            command.Parameters.AddWithValue(parameterName, cell.CurrentValue ?? DBNull.Value);
        }

        AddRowKeyParameters(command, row);
        command.CommandText = $"""
                               update {safeTableName}
                               set {string.Join(", ", setClauses)}
                               where EmpCode = @EmpCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo;
                               """;

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string safeTableName,
        TransactionPersistenceRow row,
        CancellationToken cancellationToken)
    {
        var columns = new List<string> { "[EmpCode]", "[PayGroupId]", "[WageDateFrom]", "[WageDateTo]" };
        var values = new List<string> { "@EmpCode", "@PayGroupId", "@WageDateFrom", "@WageDateTo" };
        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };

        AddRowKeyParameters(command, row);

        for (var index = 0; index < row.Cells.Count; index++)
        {
            var cell = row.Cells[index];
            var safeColumn = QuoteIdentifier(cell.ColumnKey);
            var parameterName = $"@Value{index}";
            columns.Add(safeColumn);
            values.Add(parameterName);
            command.Parameters.AddWithValue(parameterName, cell.CurrentValue ?? DBNull.Value);
        }

        command.CommandText = $"""
                               insert into {safeTableName} ({string.Join(", ", columns)})
                               values ({string.Join(", ", values)});
                               """;

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddRowKeyParameters(SqlCommand command, TransactionPersistenceRow row)
    {
        command.Parameters.AddWithValue("@EmpCode", row.EmployeeCode);
        command.Parameters.AddWithValue("@PayGroupId", row.PayGroupId);
        command.Parameters.AddWithValue("@WageDateFrom", row.WageDateFrom);
        command.Parameters.AddWithValue("@WageDateTo", row.WageDateTo);
    }

    private static string QuoteIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || !SafeIdentifierPattern.IsMatch(identifier))
        {
            throw new DataAccessException("Unsafe SQL identifier detected during transaction save.");
        }

        var builder = new StringBuilder(identifier.Length + 2);
        builder.Append('[');
        builder.Append(identifier);
        builder.Append(']');
        return builder.ToString();
    }
}
