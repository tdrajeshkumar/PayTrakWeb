using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class ImportAuditRepository : IImportAuditRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ImportAuditRepository> _logger;

    public ImportAuditRepository(IConfiguration configuration, ILogger<ImportAuditRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task WriteAsync(ImportAuditEntry entry, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           insert into dbo.ImportAuditLog
                           (
                               SessionId, ImportType, WorkflowState, ActionName,
                               ActionBy, ActionOn, Details
                           )
                           values
                           (
                               @SessionId, @ImportType, @WorkflowState, @ActionName,
                               @ActionBy, @ActionOn, @Details
                           );
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", entry.SessionId);
            command.Parameters.AddWithValue("@ImportType", entry.ImportType);
            command.Parameters.AddWithValue("@WorkflowState", entry.WorkflowState);
            command.Parameters.AddWithValue("@ActionName", entry.ActionName);
            command.Parameters.AddWithValue("@ActionBy", entry.ActionBy);
            command.Parameters.AddWithValue("@ActionOn", entry.ActionOn);
            command.Parameters.AddWithValue("@Details", (object?)entry.Details ?? DBNull.Value);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import audit write failed for session {SessionId}", entry.SessionId);
            throw new DataAccessException("Unable to write import audit log.", ex);
        }
    }

    public async Task<List<ImportAuditEntry>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select AuditId, SessionId, ImportType, WorkflowState,
                                  ActionName, ActionBy, ActionOn, Details
                           from dbo.ImportAuditLog
                           where SessionId = @SessionId
                           order by AuditId;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var result = new List<ImportAuditEntry>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new ImportAuditEntry
                {
                    AuditId = Convert.ToInt64(reader["AuditId"]),
                    SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                    ImportType = reader["ImportType"]?.ToString() ?? string.Empty,
                    WorkflowState = Convert.ToInt32(reader["WorkflowState"]),
                    ActionName = reader["ActionName"]?.ToString() ?? string.Empty,
                    ActionBy = reader["ActionBy"]?.ToString() ?? string.Empty,
                    ActionOn = Convert.ToDateTime(reader["ActionOn"]),
                    Details = reader["Details"] == DBNull.Value ? null : reader["Details"]?.ToString()
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import audit lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load import audit log.", ex);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.ImportAuditLog', 'U') is null
                           begin
                               create table dbo.ImportAuditLog
                               (
                                   AuditId bigint identity(1,1) primary key,
                                   SessionId uniqueidentifier not null,
                                   ImportType nvarchar(100) not null,
                                   WorkflowState int not null,
                                   ActionName nvarchar(100) not null,
                                   ActionBy nvarchar(100) not null,
                                   ActionOn datetime not null default(getdate()),
                                   Details nvarchar(max) null
                               );
                               create index IX_ImportAuditLog_SessionId on dbo.ImportAuditLog(SessionId);
                           end
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
