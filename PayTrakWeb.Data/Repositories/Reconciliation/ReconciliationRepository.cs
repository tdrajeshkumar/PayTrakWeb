using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Abstractions.Reconciliation;
using PayTrakWeb.Data.Models.Reconciliation;
using PayTrakWeb.Data.Reconciliation.Sql;
using PayTrakWeb.Data.Reconciliation.Sql.Builders;

namespace PayTrakWeb.Data.Repositories.Reconciliation;

public sealed class ReconciliationRepository : IReconciliationRepository
{
    private const int GrossVariance = 1;
    private const int ComponentVariance = 2;
    private const int TaxVariance = 3;
    private readonly string _connectionString;
    private readonly ILogger<ReconciliationRepository> _logger;

    public ReconciliationRepository(IConfiguration configuration, ILogger<ReconciliationRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<ReconciliationPagedDataResult<ReconciliationVarianceRowRecord>> QueryAsync(
        ReconciliationQueryRecord query,
        CancellationToken cancellationToken = default)
    {
        return query.WorkspaceType switch
        {
            GrossVariance => await QueryProjectionAsync(query, ReconciliationSql.GrossVariance, "gross variance", cancellationToken).ConfigureAwait(false),
            ComponentVariance => await QueryProjectionAsync(query, ComponentVarianceSqlBuilder.Build(), "component variance", cancellationToken).ConfigureAwait(false),
            TaxVariance => await QueryProjectionAsync(query, TaxVarianceSqlBuilder.Build(), "tax variance", cancellationToken).ConfigureAwait(false),
            _ => throw new NotSupportedException("This reconciliation workspace requires its SQL normalization pipeline before activation.")
        };
    }

    private async Task<ReconciliationPagedDataResult<ReconciliationVarianceRowRecord>> QueryProjectionAsync(
        ReconciliationQueryRecord query,
        string sql,
        string workspaceName,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
            var pageSize = query.PageSize <= 0 ? 50 : query.PageSize;
            var offset = (pageNumber - 1) * pageSize;

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection)
            {
                CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
            };
            command.Parameters.AddWithValue("@PayGroupId", query.PayGroupId);
            command.Parameters.AddWithValue("@WageMonth", query.WageMonth);
            command.Parameters.AddWithValue("@WageYear", query.WageYear);
            command.Parameters.AddWithValue("@EmployeeCode", string.IsNullOrWhiteSpace(query.EmployeeCode) ? DBNull.Value : query.EmployeeCode.Trim());
            command.Parameters.AddWithValue("@ComponentCode", string.IsNullOrWhiteSpace(query.ComponentCode) ? DBNull.Value : query.ComponentCode.Trim().ToUpperInvariant());
            command.Parameters.AddWithValue("@VarianceThreshold", query.VarianceThreshold.HasValue ? query.VarianceThreshold.Value : DBNull.Value);
            command.Parameters.AddWithValue("@ExcludeZeroVariance", query.ExcludeZeroVariance);
            command.Parameters.AddWithValue("@Offset", offset);
            command.Parameters.AddWithValue("@PageSize", pageSize);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            var totalRows = 0;
            var rawRows = 0;
            var normalizedRows = 0;
            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                totalRows = ReadInt32(reader, "TotalRows");
                normalizedRows = ReadInt32(reader, "NormalizedRows");
                rawRows = ReadInt32(reader, "RawRows");
            }

            var rows = new List<ReconciliationVarianceRowRecord>();
            await reader.NextResultAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new ReconciliationVarianceRowRecord
                {
                    EmployeeCode = reader["EmployeeCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim(),
                    ComponentName = reader["ComponentName"]?.ToString()?.Trim(),
                    PreviousAmount = ReadDecimal(reader, "PreviousAmount"),
                    CurrentAmount = ReadDecimal(reader, "CurrentAmount"),
                    VarianceAmount = ReadDecimal(reader, "VarianceAmount"),
                    VariancePercent = ReadDecimal(reader, "VariancePercent"),
                    VarianceReason = reader["VarianceReason"]?.ToString(),
                    HasAdjustmentImpact = reader["HasAdjustmentImpact"] != DBNull.Value && Convert.ToBoolean(reader["HasAdjustmentImpact"])
                });
            }

            stopwatch.Stop();
            return new ReconciliationPagedDataResult<ReconciliationVarianceRowRecord>
            {
                Rows = rows,
                TotalRows = totalRows,
                Diagnostics = new ReconciliationQueryDiagnosticsRecord
                {
                    RawRows = rawRows,
                    NormalizedRows = normalizedRows,
                    ReturnedRows = rows.Count,
                    ExecutionMilliseconds = stopwatch.ElapsedMilliseconds
                }
            };
        }
        catch (Exception ex) when (ex is not NotSupportedException)
        {
            _logger.LogError(
                ex,
                "{WorkspaceName} reconciliation query failed for pay group {PayGroupId}, wage month {WageMonth}, wage year {WageYear}",
                workspaceName,
                query.PayGroupId,
                query.WageMonth,
                query.WageYear);
            throw new DataAccessException($"Unable to load {workspaceName} reconciliation rows.", ex);
        }
    }

    private static int ReadInt32(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToInt32(reader[name]);
    }

    private static decimal ReadDecimal(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0m : Convert.ToDecimal(reader[name]);
    }
}
