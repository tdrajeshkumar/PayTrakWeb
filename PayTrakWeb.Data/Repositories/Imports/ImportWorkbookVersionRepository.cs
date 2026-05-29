using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class ImportWorkbookVersionRepository : IImportWorkbookVersionRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ImportWorkbookVersionRepository> _logger;

    public ImportWorkbookVersionRepository(IConfiguration configuration, ILogger<ImportWorkbookVersionRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<ImportWorkbookVersionRecord> CreateAsync(ImportWorkbookVersionRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           declare @NextVersionNumber int = (
                               select isnull(max(VersionNumber), 0) + 1
                               from dbo.ImportWorkbookVersion
                               where SessionId = @SessionId
                           );

                           insert into dbo.ImportWorkbookVersion
                           (
                               VersionId,
                               SessionId,
                               VersionNumber,
                               OriginalFileName,
                               StoredFileName,
                               StoredFilePath,
                               UploadedBy,
                               UploadedOn,
                               IsCommittedVersion
                           )
                           values
                           (
                               @VersionId,
                               @SessionId,
                               @NextVersionNumber,
                               @OriginalFileName,
                               @StoredFileName,
                               @StoredFilePath,
                               @UploadedBy,
                               @UploadedOn,
                               @IsCommittedVersion
                           );

                           select @NextVersionNumber;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddParameters(command, record);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            record.VersionNumber = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 1);
            return record;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import workbook version create failed for session {SessionId}", record.SessionId);
            throw new DataAccessException("Unable to create import workbook version.", ex);
        }
    }

    public async Task<ImportWorkbookVersionRecord?> GetLatestAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select top (1)
                               VersionId,
                               SessionId,
                               VersionNumber,
                               OriginalFileName,
                               StoredFileName,
                               StoredFilePath,
                               UploadedBy,
                               UploadedOn,
                               IsCommittedVersion
                           from dbo.ImportWorkbookVersion
                           where SessionId = @SessionId
                           order by VersionNumber desc, UploadedOn desc;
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
            _logger.LogError(ex, "Import workbook version lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load import workbook version.", ex);
        }
    }

    public async Task MarkCommittedAsync(Guid sessionId, Guid versionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           update dbo.ImportWorkbookVersion
                           set IsCommittedVersion = case when VersionId = @VersionId then 1 else 0 end
                           where SessionId = @SessionId;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            command.Parameters.AddWithValue("@VersionId", versionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import workbook version commit mark failed for session {SessionId} version {VersionId}", sessionId, versionId);
            throw new DataAccessException("Unable to update import workbook version state.", ex);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.ImportWorkbookVersion', 'U') is null
                           begin
                               create table dbo.ImportWorkbookVersion
                               (
                                   VersionId uniqueidentifier not null primary key,
                                   SessionId uniqueidentifier not null,
                                   VersionNumber int not null,
                                   OriginalFileName nvarchar(255) not null default(''),
                                   StoredFileName nvarchar(255) not null default(''),
                                   StoredFilePath nvarchar(500) not null default(''),
                                   UploadedBy nvarchar(100) not null default(''),
                                   UploadedOn datetime not null default(getdate()),
                                   IsCommittedVersion bit not null default(0)
                               );

                               create unique index UX_ImportWorkbookVersion_SessionId_VersionNumber
                                   on dbo.ImportWorkbookVersion(SessionId, VersionNumber);
                           end;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void AddParameters(SqlCommand command, ImportWorkbookVersionRecord record)
    {
        command.Parameters.AddWithValue("@VersionId", record.VersionId);
        command.Parameters.AddWithValue("@SessionId", record.SessionId);
        command.Parameters.AddWithValue("@OriginalFileName", record.OriginalFileName);
        command.Parameters.AddWithValue("@StoredFileName", record.StoredFileName);
        command.Parameters.AddWithValue("@StoredFilePath", record.StoredFilePath);
        command.Parameters.AddWithValue("@UploadedBy", record.UploadedBy);
        command.Parameters.AddWithValue("@UploadedOn", record.UploadedOn);
        command.Parameters.AddWithValue("@IsCommittedVersion", record.IsCommittedVersion);
    }

    private static ImportWorkbookVersionRecord Map(SqlDataReader reader)
    {
        return new ImportWorkbookVersionRecord
        {
            VersionId = reader.GetGuid(reader.GetOrdinal("VersionId")),
            SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
            VersionNumber = Convert.ToInt32(reader["VersionNumber"]),
            OriginalFileName = reader["OriginalFileName"]?.ToString() ?? string.Empty,
            StoredFileName = reader["StoredFileName"]?.ToString() ?? string.Empty,
            StoredFilePath = reader["StoredFilePath"]?.ToString() ?? string.Empty,
            UploadedBy = reader["UploadedBy"]?.ToString() ?? string.Empty,
            UploadedOn = reader.GetDateTime(reader.GetOrdinal("UploadedOn")),
            IsCommittedVersion = reader["IsCommittedVersion"] != DBNull.Value && Convert.ToBoolean(reader["IsCommittedVersion"])
        };
    }
}
