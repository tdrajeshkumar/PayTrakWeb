using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class MasterImportSessionContextRepository : IMasterImportSessionContextRepository
{
    private readonly string _connectionString;
    private readonly ILogger<MasterImportSessionContextRepository> _logger;

    public MasterImportSessionContextRepository(IConfiguration configuration, ILogger<MasterImportSessionContextRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task SaveAsync(MasterImportSessionContextRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           merge dbo.MasterImportSessionContext as target
                           using (select @SessionId as SessionId) as source
                           on target.SessionId = source.SessionId
                           when matched then
                               update set MasterName = @MasterName,
                                          DisplayName = @DisplayName,
                                          WorkflowName = @WorkflowName,
                                          SheetName = @SheetName,
                                          TargetTableName = @TargetTableName,
                                          ValidationProfile = @ValidationProfile,
                                          CommitStrategy = @CommitStrategy,
                                          SchemaDefinition = @SchemaDefinition,
                                          UploadedBy = @UploadedBy,
                                          CreatedOnUtc = @CreatedOnUtc
                           when not matched then
                               insert (SessionId, MasterName, DisplayName, WorkflowName, SheetName, TargetTableName, ValidationProfile, CommitStrategy, SchemaDefinition, UploadedBy, CreatedOnUtc)
                               values (@SessionId, @MasterName, @DisplayName, @WorkflowName, @SheetName, @TargetTableName, @ValidationProfile, @CommitStrategy, @SchemaDefinition, @UploadedBy, @CreatedOnUtc);
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", record.SessionId);
            command.Parameters.AddWithValue("@MasterName", record.MasterName);
            command.Parameters.AddWithValue("@DisplayName", record.DisplayName);
            command.Parameters.AddWithValue("@WorkflowName", record.WorkflowName);
            command.Parameters.AddWithValue("@SheetName", record.SheetName);
            command.Parameters.AddWithValue("@TargetTableName", record.TargetTableName);
            command.Parameters.AddWithValue("@ValidationProfile", record.ValidationProfile);
            command.Parameters.AddWithValue("@CommitStrategy", record.CommitStrategy);
            command.Parameters.AddWithValue("@SchemaDefinition", record.SchemaDefinition);
            command.Parameters.AddWithValue("@UploadedBy", record.UploadedBy);
            command.Parameters.AddWithValue("@CreatedOnUtc", record.CreatedOnUtc);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save master import session context for {SessionId}", record.SessionId);
            throw new DataAccessException("Unable to save master import session context.", ex);
        }
    }

    public async Task<MasterImportSessionContextRecord?> GetAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select SessionId, MasterName, DisplayName, WorkflowName, SheetName, TargetTableName,
                                  ValidationProfile, CommitStrategy, SchemaDefinition, UploadedBy, CreatedOnUtc
                           from dbo.MasterImportSessionContext
                           where SessionId = @SessionId;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return null;
            }

            return new MasterImportSessionContextRecord
            {
                SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                MasterName = reader["MasterName"]?.ToString() ?? string.Empty,
                DisplayName = reader["DisplayName"]?.ToString() ?? string.Empty,
                WorkflowName = reader["WorkflowName"]?.ToString() ?? string.Empty,
                SheetName = reader["SheetName"]?.ToString() ?? string.Empty,
                TargetTableName = reader["TargetTableName"]?.ToString() ?? string.Empty,
                ValidationProfile = reader["ValidationProfile"]?.ToString() ?? string.Empty,
                CommitStrategy = reader["CommitStrategy"]?.ToString() ?? string.Empty,
                SchemaDefinition = reader["SchemaDefinition"]?.ToString() ?? string.Empty,
                UploadedBy = reader["UploadedBy"]?.ToString() ?? string.Empty,
                CreatedOnUtc = Convert.ToDateTime(reader["CreatedOnUtc"])
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load master import session context for {SessionId}", sessionId);
            throw new DataAccessException("Unable to load master import session context.", ex);
        }
    }

    public async Task<Guid?> GetLatestOpenSessionIdAsync(string masterName, string uploadedBy, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if object_id('dbo.ImportSession', 'U') is null
                           begin
                               select cast(null as uniqueidentifier);
                               return;
                           end

                           select top 1 ctx.SessionId
                           from dbo.MasterImportSessionContext ctx
                           inner join dbo.ImportSession sess on sess.SessionId = ctx.SessionId
                           where ctx.MasterName = @MasterName
                             and ctx.UploadedBy = @UploadedBy
                             and sess.WorkflowState not in (8, 10)
                           order by sess.LastUpdatedOn desc;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@MasterName", masterName);
            command.Parameters.AddWithValue("@UploadedBy", uploadedBy);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            var scalar = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
            if (scalar is null || scalar == DBNull.Value)
            {
                return null;
            }

            return (Guid)scalar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load latest open master import session for {MasterName} / {UploadedBy}", masterName, uploadedBy);
            throw new DataAccessException("Unable to inspect existing master import sessions.", ex);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.MasterImportSessionContext', 'U') is null
                           begin
                               create table dbo.MasterImportSessionContext
                               (
                                   SessionId uniqueidentifier not null primary key,
                                   MasterName nvarchar(100) not null,
                                   DisplayName nvarchar(150) not null,
                                   WorkflowName nvarchar(150) not null,
                                   SheetName nvarchar(200) not null,
                                   TargetTableName nvarchar(150) not null,
                                   ValidationProfile nvarchar(200) not null,
                                   CommitStrategy nvarchar(200) not null,
                                   SchemaDefinition nvarchar(200) not null,
                                   UploadedBy nvarchar(100) not null,
                                   CreatedOnUtc datetime not null
                               );
                           end
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
