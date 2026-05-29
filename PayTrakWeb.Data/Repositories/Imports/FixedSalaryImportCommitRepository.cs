using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class FixedSalaryImportCommitRepository : IFixedSalaryImportCommitRepository
{
    private static readonly Regex SafeIdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly string _connectionString;
    private readonly ILogger<FixedSalaryImportCommitRepository> _logger;

    public FixedSalaryImportCommitRepository(IConfiguration configuration, ILogger<FixedSalaryImportCommitRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<int> CommitAsync(
        int payGroupId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        IReadOnlyCollection<FixedSalaryImportDumpRecord> stagedRows,
        IReadOnlyCollection<string> allowedComponentCodes,
        Guid operationId,
        CancellationToken cancellationToken = default)
    {
        if (stagedRows.Count == 0)
        {
            return 0;
        }

        var allowedSet = new HashSet<string>(allowedComponentCodes, StringComparer.OrdinalIgnoreCase);
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                var savedRows = 0;
                foreach (var employeeGroup in stagedRows.GroupBy(item => item.EmployeeCode, StringComparer.OrdinalIgnoreCase))
                {
                    var snapshot = await LoadRowSnapshotAsync(connection, (SqlTransaction)transaction, payGroupId, wageDateFrom, wageDateTo, employeeGroup.Key, allowedSet, cancellationToken).ConfigureAwait(false);

                    foreach (var stagedRow in employeeGroup)
                    {
                        if (allowedSet.Contains(stagedRow.ComponentCode))
                        {
                            snapshot[stagedRow.ComponentCode] = stagedRow.Amount;
                        }
                    }

                    var exactRowExists = await ExactRowExistsAsync(connection, (SqlTransaction)transaction, payGroupId, wageDateFrom, wageDateTo, employeeGroup.Key, cancellationToken).ConfigureAwait(false);
                    if (exactRowExists)
                    {
                        await UpdateExactRowAsync(connection, (SqlTransaction)transaction, payGroupId, wageDateFrom, wageDateTo, employeeGroup.Key, snapshot, cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        await InsertRowAsync(connection, (SqlTransaction)transaction, payGroupId, wageDateFrom, wageDateTo, employeeGroup.Key, snapshot, cancellationToken).ConfigureAwait(false);
                    }

                    savedRows++;
                }

                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Fixed salary import commit completed OperationId={OperationId} PayGroupId={PayGroupId} EmployeeCount={EmployeeCount}", operationId, payGroupId, savedRows);
                return savedRows;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogWarning(ex, "Fixed salary import commit rolled back OperationId={OperationId} PayGroupId={PayGroupId}", operationId, payGroupId);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fixed salary import commit failed OperationId={OperationId} PayGroupId={PayGroupId}", operationId, payGroupId);
            throw new DataAccessException("Unable to commit fixed salary import rows.", ex);
        }
    }

    private static async Task<bool> ExactRowExistsAsync(SqlConnection connection, SqlTransaction transaction, int payGroupId, DateTime wageDateFrom, DateTime wageDateTo, string employeeCode, CancellationToken cancellationToken)
    {
        const string sql = """
                           select count(1)
                           from dbo.EmpFixedSalaryMaster
                           where EmpCode = @EmpCode
                             and PayGroupId = @PayGroupId
                             and WageDateFrom = @WageDateFrom
                             and WageDateTo = @WageDateTo;
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@EmpCode", employeeCode);
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        command.Parameters.AddWithValue("@WageDateFrom", wageDateFrom);
        command.Parameters.AddWithValue("@WageDateTo", wageDateTo);
        var count = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0);
        return count > 0;
    }

    private static async Task<Dictionary<string, decimal?>> LoadRowSnapshotAsync(SqlConnection connection, SqlTransaction transaction, int payGroupId, DateTime wageDateFrom, DateTime wageDateTo, string employeeCode, IReadOnlyCollection<string> allowedComponents, CancellationToken cancellationToken)
    {
        var snapshot = allowedComponents.ToDictionary(component => component, _ => (decimal?)null, StringComparer.OrdinalIgnoreCase);
        if (allowedComponents.Count == 0)
        {
            return snapshot;
        }

        var columns = string.Join(", ", allowedComponents.Select(QuoteIdentifier));
        var sql = $"""
                   select top 1 {columns}
                   from dbo.EmpFixedSalaryMaster
                   where EmpCode = @EmpCode
                     and PayGroupId = @PayGroupId
                     and isnull(WageDateFrom, @WageDateFrom) <= @WageDateFrom
                     and isnull(WageDateTo, @WageDateTo) <= @WageDateTo
                   order by Id desc;
                   """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@EmpCode", employeeCode);
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        command.Parameters.AddWithValue("@WageDateFrom", wageDateFrom);
        command.Parameters.AddWithValue("@WageDateTo", wageDateTo);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            return snapshot;
        }

        foreach (var component in allowedComponents)
        {
            snapshot[component] = reader[component] == DBNull.Value ? null : Convert.ToDecimal(reader[component]);
        }

        return snapshot;
    }

    private static async Task UpdateExactRowAsync(SqlConnection connection, SqlTransaction transaction, int payGroupId, DateTime wageDateFrom, DateTime wageDateTo, string employeeCode, IReadOnlyDictionary<string, decimal?> snapshot, CancellationToken cancellationToken)
    {
        var setClauses = new List<string>();
        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };
        var index = 0;
        foreach (var kvp in snapshot)
        {
            var parameterName = $"@Value{index++}";
            setClauses.Add($"{QuoteIdentifier(kvp.Key)} = {parameterName}");
            command.Parameters.AddWithValue(parameterName, (object?)kvp.Value ?? DBNull.Value);
        }

        command.Parameters.AddWithValue("@EmpCode", employeeCode);
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        command.Parameters.AddWithValue("@WageDateFrom", wageDateFrom);
        command.Parameters.AddWithValue("@WageDateTo", wageDateTo);
        command.CommandText = $"""
                               update dbo.EmpFixedSalaryMaster
                               set {string.Join(", ", setClauses)}
                               where EmpCode = @EmpCode
                                 and PayGroupId = @PayGroupId
                                 and WageDateFrom = @WageDateFrom
                                 and WageDateTo = @WageDateTo;
                               """;
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task InsertRowAsync(SqlConnection connection, SqlTransaction transaction, int payGroupId, DateTime wageDateFrom, DateTime wageDateTo, string employeeCode, IReadOnlyDictionary<string, decimal?> snapshot, CancellationToken cancellationToken)
    {
        var columns = new List<string> { "[EmpCode]", "[PayGroupId]", "[WageDateFrom]", "[WageDateTo]", "[EffectiveDateFrom]", "[AppliedFrom]" };
        var values = new List<string> { "@EmpCode", "@PayGroupId", "@WageDateFrom", "@WageDateTo", "@EffectiveDateFrom", "@AppliedFrom" };
        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };
        command.Parameters.AddWithValue("@EmpCode", employeeCode);
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        command.Parameters.AddWithValue("@WageDateFrom", wageDateFrom);
        command.Parameters.AddWithValue("@WageDateTo", wageDateTo);
        command.Parameters.AddWithValue("@EffectiveDateFrom", wageDateFrom.Date);
        command.Parameters.AddWithValue("@AppliedFrom", wageDateFrom.Date);

        var index = 0;
        foreach (var kvp in snapshot)
        {
            var parameterName = $"@Value{index++}";
            columns.Add(QuoteIdentifier(kvp.Key));
            values.Add(parameterName);
            command.Parameters.AddWithValue(parameterName, (object?)kvp.Value ?? DBNull.Value);
        }

        command.CommandText = $"""
                               insert into dbo.EmpFixedSalaryMaster ({string.Join(", ", columns)})
                               values ({string.Join(", ", values)});
                               """;
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string QuoteIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || !SafeIdentifierPattern.IsMatch(identifier))
        {
            throw new DataAccessException("Unsafe SQL identifier detected during fixed salary import commit.");
        }

        var builder = new StringBuilder(identifier.Length + 2);
        builder.Append('[').Append(identifier).Append(']');
        return builder.ToString();
    }
}
