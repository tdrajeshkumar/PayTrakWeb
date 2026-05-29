using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class FixedSalaryImportStagingRepository : IFixedSalaryImportStagingRepository
{
    private readonly string _connectionString;
    private readonly ILogger<FixedSalaryImportStagingRepository> _logger;

    public FixedSalaryImportStagingRepository(IConfiguration configuration, ILogger<FixedSalaryImportStagingRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task BulkInsertAsync(Guid sessionId, List<FixedSalaryImportDumpRecord> rows, CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await ClearAsync(sessionId, cancellationToken).ConfigureAwait(false);

            if (rows.Count == 0)
            {
                return;
            }

            var table = new DataTable();
            table.Columns.Add("SessionId", typeof(Guid));
            table.Columns.Add("RowNumber", typeof(int));
            table.Columns.Add("EmployeeCode", typeof(string));
            table.Columns.Add("ComponentCode", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("ValidationStatus", typeof(string));
            table.Columns.Add("ValidationMessage", typeof(string));

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                dataRow["SessionId"] = row.SessionId;
                dataRow["RowNumber"] = row.RowNumber;
                dataRow["EmployeeCode"] = row.EmployeeCode;
                dataRow["ComponentCode"] = row.ComponentCode;
                dataRow["Amount"] = (object?)row.Amount ?? DBNull.Value;
                dataRow["ValidationStatus"] = row.ValidationStatus;
                dataRow["ValidationMessage"] = row.ValidationMessage;
                table.Rows.Add(dataRow);
            }

            using var bulkCopy = new SqlBulkCopy(_connectionString, SqlBulkCopyOptions.Default);
            bulkCopy.DestinationTableName = "dbo.FixedSalaryImportDump";
            bulkCopy.ColumnMappings.Add("SessionId", "SessionId");
            bulkCopy.ColumnMappings.Add("RowNumber", "RowNumber");
            bulkCopy.ColumnMappings.Add("EmployeeCode", "EmployeeCode");
            bulkCopy.ColumnMappings.Add("ComponentCode", "ComponentCode");
            bulkCopy.ColumnMappings.Add("Amount", "Amount");
            bulkCopy.ColumnMappings.Add("ValidationStatus", "ValidationStatus");
            bulkCopy.ColumnMappings.Add("ValidationMessage", "ValidationMessage");
            await bulkCopy.WriteToServerAsync(table, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fixed salary staging bulk insert failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to stage fixed salary import rows.", ex);
        }
    }

    public async Task<List<FixedSalaryImportDumpRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select DumpId, SessionId, RowNumber, EmployeeCode, ComponentCode,
                                  Amount, ValidationStatus, ValidationMessage, CreatedOn
                           from dbo.FixedSalaryImportDump
                           where SessionId = @SessionId
                           order by RowNumber, EmployeeCode, ComponentCode;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var result = new List<FixedSalaryImportDumpRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new FixedSalaryImportDumpRecord
                {
                    DumpId = Convert.ToInt64(reader["DumpId"]),
                    SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                    RowNumber = Convert.ToInt32(reader["RowNumber"]),
                    EmployeeCode = reader["EmployeeCode"]?.ToString() ?? string.Empty,
                    ComponentCode = reader["ComponentCode"]?.ToString() ?? string.Empty,
                    Amount = reader["Amount"] == DBNull.Value ? null : Convert.ToDecimal(reader["Amount"]),
                    ValidationStatus = reader["ValidationStatus"]?.ToString() ?? string.Empty,
                    ValidationMessage = reader["ValidationMessage"]?.ToString() ?? string.Empty,
                    CreatedOn = Convert.ToDateTime(reader["CreatedOn"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fixed salary staging lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load staged fixed salary rows.", ex);
        }
    }

    public async Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = "delete from dbo.FixedSalaryImportDump where SessionId = @SessionId;";

        await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SessionId", sessionId);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.FixedSalaryImportDump', 'U') is null
                           begin
                               create table dbo.FixedSalaryImportDump
                               (
                                   DumpId bigint identity(1,1) primary key,
                                   SessionId uniqueidentifier not null,
                                   RowNumber int not null default(0),
                                   EmployeeCode nvarchar(50) not null,
                                   ComponentCode nvarchar(100) not null,
                                   Amount decimal(18,2) null,
                                   ValidationStatus nvarchar(50) null,
                                   ValidationMessage nvarchar(max) null,
                                   CreatedOn datetime not null default(getdate())
                               );
                               create index IX_FixedSalaryImportDump_SessionId on dbo.FixedSalaryImportDump(SessionId);
                           end
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
