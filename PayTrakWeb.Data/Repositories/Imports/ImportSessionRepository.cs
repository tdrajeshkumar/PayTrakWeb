using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class ImportSessionRepository : IImportSessionRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ImportSessionRepository> _logger;

    public ImportSessionRepository(IConfiguration configuration, ILogger<ImportSessionRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task CreateAsync(ImportSessionRecord session, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           insert into dbo.ImportSession
                           (
                               SessionId, ImportType, WorkflowFamily, ChangeMode, WorkspaceHostType, FileName, UploadedBy, OwnerId, SessionScope, OwnershipKey, UploadedOn, WorkflowState,
                               TotalRows, ValidRows, InvalidRows, HasDuplicates, LastUpdatedOn,
                               PayGroupId, WageDateFrom, WageDateTo, StoredFileName, StoredFilePath,
                               IsBackgroundExecutionEnabled, ProcessingNode, ProcessingStartedOn
                           )
                           values
                           (
                               @SessionId, @ImportType, @WorkflowFamily, @ChangeMode, @WorkspaceHostType, @FileName, @UploadedBy, @OwnerId, @SessionScope, @OwnershipKey, @UploadedOn, @WorkflowState,
                               @TotalRows, @ValidRows, @InvalidRows, @HasDuplicates, @LastUpdatedOn,
                               @PayGroupId, @WageDateFrom, @WageDateTo, @StoredFileName, @StoredFilePath,
                               @IsBackgroundExecutionEnabled, @ProcessingNode, @ProcessingStartedOn
                           );
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddParameters(command, session);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import session create failed for session {SessionId}", session.SessionId);
            throw new DataAccessException("Unable to create import session.", ex);
        }
    }

    public async Task<ImportSessionRecord?> GetAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select SessionId, ImportType, FileName, UploadedBy, OwnerId, SessionScope, OwnershipKey, UploadedOn, WorkflowState,
                                  WorkflowFamily, ChangeMode, WorkspaceHostType,
                                  TotalRows, ValidRows, InvalidRows, HasDuplicates, LastUpdatedOn,
                                  PayGroupId, WageDateFrom, WageDateTo, StoredFileName, StoredFilePath,
                                  IsBackgroundExecutionEnabled, ProcessingNode, ProcessingStartedOn
                           from dbo.ImportSession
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

            return Map(reader);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import session lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load import session.", ex);
        }
    }

    public async Task UpdateAsync(ImportSessionRecord session, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           update dbo.ImportSession
                           set WorkflowFamily = @WorkflowFamily,
                               ChangeMode = @ChangeMode,
                               WorkspaceHostType = @WorkspaceHostType,
                               FileName = @FileName,
                               UploadedBy = @UploadedBy,
                               OwnerId = @OwnerId,
                               SessionScope = @SessionScope,
                               OwnershipKey = @OwnershipKey,
                               UploadedOn = @UploadedOn,
                               WorkflowState = @WorkflowState,
                               TotalRows = @TotalRows,
                               ValidRows = @ValidRows,
                               InvalidRows = @InvalidRows,
                               HasDuplicates = @HasDuplicates,
                               LastUpdatedOn = @LastUpdatedOn,
                               PayGroupId = @PayGroupId,
                               WageDateFrom = @WageDateFrom,
                               WageDateTo = @WageDateTo,
                               StoredFileName = @StoredFileName,
                               StoredFilePath = @StoredFilePath,
                               IsBackgroundExecutionEnabled = @IsBackgroundExecutionEnabled,
                               ProcessingNode = @ProcessingNode,
                               ProcessingStartedOn = @ProcessingStartedOn
                           where SessionId = @SessionId;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddParameters(command, session);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import session update failed for session {SessionId}", session.SessionId);
            throw new DataAccessException("Unable to update import session.", ex);
        }
    }

    public async Task<IReadOnlyList<ImportSessionRecord>> GetExpiredAsync(DateTime cutoffUtc, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select SessionId, ImportType, FileName, UploadedBy, OwnerId, SessionScope, OwnershipKey, UploadedOn, WorkflowState,
                                  WorkflowFamily, ChangeMode, WorkspaceHostType,
                                  TotalRows, ValidRows, InvalidRows, HasDuplicates, LastUpdatedOn,
                                  PayGroupId, WageDateFrom, WageDateTo, StoredFileName, StoredFilePath,
                                  IsBackgroundExecutionEnabled, ProcessingNode, ProcessingStartedOn
                           from dbo.ImportSession
                           where LastUpdatedOn < @CutoffUtc
                             and WorkflowState in (@CommittedState, @ArchivedState, @FailedState, @RecoverableFailureState);
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var result = new List<ImportSessionRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CutoffUtc", cutoffUtc);
            command.Parameters.AddWithValue("@CommittedState", 8);
            command.Parameters.AddWithValue("@ArchivedState", 10);
            command.Parameters.AddWithValue("@FailedState", 9);
            command.Parameters.AddWithValue("@RecoverableFailureState", 13);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(Map(reader));
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import session cleanup lookup failed.");
            throw new DataAccessException("Unable to load expired import sessions.", ex);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.ImportSession', 'U') is null
                           begin
                               create table dbo.ImportSession
                               (
                                   SessionId uniqueidentifier not null primary key,
                                   ImportType nvarchar(100) not null,
                                   WorkflowFamily int not null default(0),
                                   ChangeMode int not null default(0),
                                   WorkspaceHostType int not null default(0),
                                   FileName nvarchar(255) not null,
                                   UploadedBy nvarchar(100) not null,
                                   OwnerId nvarchar(100) not null default(''),
                                   SessionScope int not null default(1),
                                   OwnershipKey nvarchar(200) null,
                                   UploadedOn datetime not null,
                                   WorkflowState int not null,
                                   TotalRows int not null default(0),
                                   ValidRows int not null default(0),
                                   InvalidRows int not null default(0),
                                   HasDuplicates bit not null default(0),
                                   LastUpdatedOn datetime not null default(getdate()),
                                   PayGroupId int null,
                                   WageDateFrom datetime null,
                                   WageDateTo datetime null,
                                   StoredFileName nvarchar(255) not null default(''),
                                   StoredFilePath nvarchar(500) not null default(''),
                                   IsBackgroundExecutionEnabled bit not null default(0),
                                   ProcessingNode nvarchar(100) null,
                                   ProcessingStartedOn datetime null
                               );
                           end
                           if col_length('dbo.ImportSession', 'WorkflowFamily') is null
                               alter table dbo.ImportSession add WorkflowFamily int not null constraint DF_ImportSession_WorkflowFamily default(0);
                           if col_length('dbo.ImportSession', 'ChangeMode') is null
                               alter table dbo.ImportSession add ChangeMode int not null constraint DF_ImportSession_ChangeMode default(0);
                           if col_length('dbo.ImportSession', 'WorkspaceHostType') is null
                               alter table dbo.ImportSession add WorkspaceHostType int not null constraint DF_ImportSession_WorkspaceHostType default(0);
                           if col_length('dbo.ImportSession', 'IsBackgroundExecutionEnabled') is null
                               alter table dbo.ImportSession add IsBackgroundExecutionEnabled bit not null constraint DF_ImportSession_IsBackgroundExecutionEnabled default(0);
                           if col_length('dbo.ImportSession', 'OwnerId') is null
                               alter table dbo.ImportSession add OwnerId nvarchar(100) not null constraint DF_ImportSession_OwnerId default('');
                           if col_length('dbo.ImportSession', 'SessionScope') is null
                               alter table dbo.ImportSession add SessionScope int not null constraint DF_ImportSession_SessionScope default(1);
                           if col_length('dbo.ImportSession', 'OwnershipKey') is null
                               alter table dbo.ImportSession add OwnershipKey nvarchar(200) null;
                           if col_length('dbo.ImportSession', 'ProcessingNode') is null
                               alter table dbo.ImportSession add ProcessingNode nvarchar(100) null;
                           if col_length('dbo.ImportSession', 'ProcessingStartedOn') is null
                               alter table dbo.ImportSession add ProcessingStartedOn datetime null;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void AddParameters(SqlCommand command, ImportSessionRecord session)
    {
        command.Parameters.AddWithValue("@SessionId", session.SessionId);
        command.Parameters.AddWithValue("@ImportType", session.ImportType);
        command.Parameters.AddWithValue("@WorkflowFamily", session.WorkflowFamily);
        command.Parameters.AddWithValue("@ChangeMode", session.ChangeMode);
        command.Parameters.AddWithValue("@WorkspaceHostType", session.WorkspaceHostType);
        command.Parameters.AddWithValue("@FileName", session.FileName);
        command.Parameters.AddWithValue("@UploadedBy", session.UploadedBy);
        command.Parameters.AddWithValue("@OwnerId", session.OwnerId);
        command.Parameters.AddWithValue("@SessionScope", session.SessionScope);
        command.Parameters.AddWithValue("@OwnershipKey", (object?)session.OwnershipKey ?? DBNull.Value);
        command.Parameters.AddWithValue("@UploadedOn", session.UploadedOn);
        command.Parameters.AddWithValue("@WorkflowState", (int)session.WorkflowState);
        command.Parameters.AddWithValue("@TotalRows", session.TotalRows);
        command.Parameters.AddWithValue("@ValidRows", session.ValidRows);
        command.Parameters.AddWithValue("@InvalidRows", session.InvalidRows);
        command.Parameters.AddWithValue("@HasDuplicates", session.HasDuplicates);
        command.Parameters.AddWithValue("@LastUpdatedOn", session.LastUpdatedOn);
        command.Parameters.AddWithValue("@PayGroupId", (object?)session.PayGroupId ?? DBNull.Value);
        command.Parameters.AddWithValue("@WageDateFrom", (object?)session.WageDateFrom ?? DBNull.Value);
        command.Parameters.AddWithValue("@WageDateTo", (object?)session.WageDateTo ?? DBNull.Value);
        command.Parameters.AddWithValue("@StoredFileName", session.StoredFileName);
        command.Parameters.AddWithValue("@StoredFilePath", session.StoredFilePath);
        command.Parameters.AddWithValue("@IsBackgroundExecutionEnabled", session.IsBackgroundExecutionEnabled);
        command.Parameters.AddWithValue("@ProcessingNode", (object?)session.ProcessingNode ?? DBNull.Value);
        command.Parameters.AddWithValue("@ProcessingStartedOn", (object?)session.ProcessingStartedOn ?? DBNull.Value);
    }

    private static ImportSessionRecord Map(SqlDataReader reader)
    {
        return new ImportSessionRecord
        {
            SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
            ImportType = reader["ImportType"]?.ToString() ?? string.Empty,
            WorkflowFamily = reader["WorkflowFamily"] == DBNull.Value ? 0 : Convert.ToInt32(reader["WorkflowFamily"]),
            ChangeMode = reader["ChangeMode"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ChangeMode"]),
            WorkspaceHostType = reader["WorkspaceHostType"] == DBNull.Value ? 0 : Convert.ToInt32(reader["WorkspaceHostType"]),
            FileName = reader["FileName"]?.ToString() ?? string.Empty,
            UploadedBy = reader["UploadedBy"]?.ToString() ?? string.Empty,
            OwnerId = reader["OwnerId"]?.ToString() ?? string.Empty,
            SessionScope = reader["SessionScope"] == DBNull.Value ? 1 : Convert.ToInt32(reader["SessionScope"]),
            OwnershipKey = reader["OwnershipKey"] == DBNull.Value ? null : reader["OwnershipKey"]?.ToString(),
            UploadedOn = reader.GetDateTime(reader.GetOrdinal("UploadedOn")),
            WorkflowState = Convert.ToInt32(reader["WorkflowState"]),
            TotalRows = Convert.ToInt32(reader["TotalRows"]),
            ValidRows = Convert.ToInt32(reader["ValidRows"]),
            InvalidRows = Convert.ToInt32(reader["InvalidRows"]),
            HasDuplicates = Convert.ToBoolean(reader["HasDuplicates"]),
            LastUpdatedOn = reader.GetDateTime(reader.GetOrdinal("LastUpdatedOn")),
            PayGroupId = reader["PayGroupId"] == DBNull.Value ? null : Convert.ToInt32(reader["PayGroupId"]),
            WageDateFrom = reader["WageDateFrom"] == DBNull.Value ? null : Convert.ToDateTime(reader["WageDateFrom"]),
            WageDateTo = reader["WageDateTo"] == DBNull.Value ? null : Convert.ToDateTime(reader["WageDateTo"]),
            StoredFileName = reader["StoredFileName"]?.ToString() ?? string.Empty,
            StoredFilePath = reader["StoredFilePath"]?.ToString() ?? string.Empty,
            IsBackgroundExecutionEnabled = reader["IsBackgroundExecutionEnabled"] != DBNull.Value && Convert.ToBoolean(reader["IsBackgroundExecutionEnabled"]),
            ProcessingNode = reader["ProcessingNode"] == DBNull.Value ? null : reader["ProcessingNode"]?.ToString(),
            ProcessingStartedOn = reader["ProcessingStartedOn"] == DBNull.Value ? null : Convert.ToDateTime(reader["ProcessingStartedOn"])
        };
    }
}
