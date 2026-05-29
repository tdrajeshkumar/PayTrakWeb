using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class MasterImportStageRepository : IMasterImportStageRepository
{
    private readonly string _connectionString;
    private readonly ILogger<MasterImportStageRepository> _logger;

    public MasterImportStageRepository(IConfiguration configuration, ILogger<MasterImportStageRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task ReplaceAsync(Guid sessionId, IReadOnlyCollection<MasterImportStageRecord> rows, CancellationToken cancellationToken = default)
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
            table.Columns.Add("MasterName", typeof(string));
            table.Columns.Add("WorkflowName", typeof(string));
            table.Columns.Add("SheetName", typeof(string));
            table.Columns.Add("RowNumber", typeof(int));
            table.Columns.Add("ShortName", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("IsValid", typeof(bool));
            table.Columns.Add("ValidationErrors", typeof(string));
            table.Columns.Add("IsCommitted", typeof(bool));

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                dataRow["SessionId"] = row.SessionId;
                dataRow["MasterName"] = row.MasterName;
                dataRow["WorkflowName"] = row.WorkflowName;
                dataRow["SheetName"] = row.SheetName;
                dataRow["RowNumber"] = row.RowNumber;
                dataRow["ShortName"] = row.ShortName;
                dataRow["Name"] = row.Name;
                dataRow["IsValid"] = row.IsValid;
                dataRow["ValidationErrors"] = row.ValidationErrors;
                dataRow["IsCommitted"] = row.IsCommitted;
                table.Rows.Add(dataRow);
            }

            using var bulkCopy = new SqlBulkCopy(_connectionString, SqlBulkCopyOptions.Default);
            bulkCopy.DestinationTableName = "dbo.MasterImportStage";
            bulkCopy.ColumnMappings.Add("SessionId", "SessionId");
            bulkCopy.ColumnMappings.Add("MasterName", "MasterName");
            bulkCopy.ColumnMappings.Add("WorkflowName", "WorkflowName");
            bulkCopy.ColumnMappings.Add("SheetName", "SheetName");
            bulkCopy.ColumnMappings.Add("RowNumber", "RowNumber");
            bulkCopy.ColumnMappings.Add("ShortName", "ShortName");
            bulkCopy.ColumnMappings.Add("Name", "Name");
            bulkCopy.ColumnMappings.Add("IsValid", "IsValid");
            bulkCopy.ColumnMappings.Add("ValidationErrors", "ValidationErrors");
            bulkCopy.ColumnMappings.Add("IsCommitted", "IsCommitted");
            await bulkCopy.WriteToServerAsync(table, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import staging replace failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to stage master import rows.", ex);
        }
    }

    public async Task<IReadOnlyList<MasterImportStageRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select StageId, SessionId, MasterName, WorkflowName, SheetName, RowNumber,
                                  ShortName, Name, IsValid, ValidationErrors, IsCommitted, CreatedOnUtc, CommittedOnUtc
                           from dbo.MasterImportStage
                           where SessionId = @SessionId
                           order by RowNumber, StageId;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var rows = new List<MasterImportStageRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new MasterImportStageRecord
                {
                    StageId = Convert.ToInt64(reader["StageId"]),
                    SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                    MasterName = reader["MasterName"]?.ToString() ?? string.Empty,
                    WorkflowName = reader["WorkflowName"]?.ToString() ?? string.Empty,
                    SheetName = reader["SheetName"]?.ToString() ?? string.Empty,
                    RowNumber = Convert.ToInt32(reader["RowNumber"]),
                    ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    IsValid = Convert.ToBoolean(reader["IsValid"]),
                    ValidationErrors = reader["ValidationErrors"]?.ToString() ?? string.Empty,
                    IsCommitted = Convert.ToBoolean(reader["IsCommitted"]),
                    CreatedOnUtc = Convert.ToDateTime(reader["CreatedOnUtc"]),
                    CommittedOnUtc = reader["CommittedOnUtc"] == DBNull.Value ? null : Convert.ToDateTime(reader["CommittedOnUtc"])
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import stage lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load staged master import rows.", ex);
        }
    }

    public async Task MarkCommittedAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           update dbo.MasterImportStage
                           set IsCommitted = 1,
                               CommittedOnUtc = getutcdate()
                           where SessionId = @SessionId
                             and IsValid = 1;
                           """;

        await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SessionId", sessionId);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = "delete from dbo.MasterImportStage where SessionId = @SessionId;";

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
                           if object_id('dbo.MasterImportStage', 'U') is null
                           begin
                               create table dbo.MasterImportStage
                               (
                                   StageId bigint identity(1,1) primary key,
                                   SessionId uniqueidentifier not null,
                                   MasterName nvarchar(100) not null,
                                   WorkflowName nvarchar(150) not null,
                                   SheetName nvarchar(200) not null,
                                   RowNumber int not null,
                                   ShortName nvarchar(200) not null,
                                   Name nvarchar(500) not null,
                                   IsValid bit not null default(0),
                                   ValidationErrors nvarchar(max) null,
                                   IsCommitted bit not null default(0),
                                   CreatedOnUtc datetime not null default(getutcdate()),
                                   CommittedOnUtc datetime null
                               );
                               create index IX_MasterImportStage_SessionId on dbo.MasterImportStage(SessionId);
                           end
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
