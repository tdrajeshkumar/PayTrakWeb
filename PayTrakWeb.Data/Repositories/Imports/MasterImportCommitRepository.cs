using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class MasterImportCommitRepository : IMasterImportCommitRepository
{
    private static readonly Regex SafeIdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly string _connectionString;
    private readonly ILogger<MasterImportCommitRepository> _logger;

    public MasterImportCommitRepository(IConfiguration configuration, ILogger<MasterImportCommitRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public Task<HashSet<string>> GetExistingShortNamesAsync(string targetTableName, CancellationToken cancellationToken = default)
    {
        return LoadLookupAsync(targetTableName, "ShortName", cancellationToken);
    }

    public Task<HashSet<string>> GetExistingNamesAsync(string targetTableName, CancellationToken cancellationToken = default)
    {
        return LoadLookupAsync(targetTableName, "Name", cancellationToken);
    }

    public async Task<int> CommitAsync(string targetTableName, IReadOnlyCollection<(string ShortName, string Name)> rows, CancellationToken cancellationToken = default)
    {
        if (rows.Count == 0)
        {
            return 0;
        }

        var tableName = QuoteIdentifier(targetTableName);
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                var insertedRows = 0;
                foreach (var row in rows)
                {
                    var sql = $"insert into {tableName} ([ShortName], [Name]) values (@ShortName, @Name);";
                    await using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
                    command.Parameters.AddWithValue("@ShortName", row.ShortName);
                    command.Parameters.AddWithValue("@Name", row.Name);
                    await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    insertedRows++;
                }

                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                return insertedRows;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogWarning(ex, "Master import commit rolled back for table {TargetTableName}", targetTableName);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import commit failed for table {TargetTableName}", targetTableName);
            throw new DataAccessException("Unable to commit master import rows.", ex);
        }
    }

    private async Task<HashSet<string>> LoadLookupAsync(string targetTableName, string columnName, CancellationToken cancellationToken)
    {
        var tableName = QuoteIdentifier(targetTableName);
        var safeColumn = QuoteIdentifier(columnName);
        var sql = $"select {safeColumn} from {tableName} where isnull({safeColumn}, '') <> '';";
        try
        {
            var values = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var value = reader[0]?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    values.Add(value);
                }
            }

            return values;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import lookup failed for table {TargetTableName} column {ColumnName}", targetTableName, columnName);
            throw new DataAccessException("Unable to load existing master import values.", ex);
        }
    }

    private static string QuoteIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || !SafeIdentifierPattern.IsMatch(identifier))
        {
            throw new DataAccessException("Unsafe SQL identifier detected during master import.");
        }

        var builder = new StringBuilder(identifier.Length + 2);
        builder.Append('[').Append(identifier).Append(']');
        return builder.ToString();
    }
}
