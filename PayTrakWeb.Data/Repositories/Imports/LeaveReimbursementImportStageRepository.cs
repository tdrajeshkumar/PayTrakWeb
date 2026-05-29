using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class LeaveReimbursementImportStageRepository : ILeaveReimbursementImportStageRepository
{
    private readonly string _connectionString;
    private readonly ILogger<LeaveReimbursementImportStageRepository> _logger;

    public LeaveReimbursementImportStageRepository(IConfiguration configuration, ILogger<LeaveReimbursementImportStageRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = "delete from dbo.LeaveReimbursementImportStage where SessionId = @SessionId;";
        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import stage clear failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to clear leave/reimbursement import stage rows.", ex);
        }
    }

    public async Task BulkInsertAsync(Guid sessionId, IReadOnlyCollection<LeaveReimbursementImportStageRecord> rows, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           insert into dbo.LeaveReimbursementImportStage
                           (SessionId, RowNumber, EmployeeCode, ValidationStatus, ValidationMessage, IsDuplicate, PayloadJson)
                           values
                           (@SessionId, @RowNumber, @EmployeeCode, @ValidationStatus, @ValidationMessage, @IsDuplicate, @PayloadJson);
                           """;
        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            foreach (var row in rows)
            {
                await using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@SessionId", sessionId);
                command.Parameters.AddWithValue("@RowNumber", row.RowNumber);
                command.Parameters.AddWithValue("@EmployeeCode", row.EmployeeCode);
                command.Parameters.AddWithValue("@ValidationStatus", row.ValidationStatus);
                command.Parameters.AddWithValue("@ValidationMessage", row.ValidationMessage);
                command.Parameters.AddWithValue("@IsDuplicate", row.IsDuplicate);
                command.Parameters.AddWithValue("@PayloadJson", row.PayloadJson);
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import stage insert failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to stage leave/reimbursement import rows.", ex);
        }
    }

    public async Task<IReadOnlyList<LeaveReimbursementImportStageRecord>> GetBySessionAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select SessionId, RowNumber, EmployeeCode, ValidationStatus, ValidationMessage, IsDuplicate, PayloadJson
                           from dbo.LeaveReimbursementImportStage
                           where SessionId = @SessionId
                           order by RowNumber;
                           """;
        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var result = new List<LeaveReimbursementImportStageRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new LeaveReimbursementImportStageRecord
                {
                    SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                    RowNumber = Convert.ToInt32(reader["RowNumber"]),
                    EmployeeCode = reader["EmployeeCode"]?.ToString() ?? string.Empty,
                    ValidationStatus = reader["ValidationStatus"]?.ToString() ?? string.Empty,
                    ValidationMessage = reader["ValidationMessage"]?.ToString() ?? string.Empty,
                    IsDuplicate = reader["IsDuplicate"] != DBNull.Value && Convert.ToBoolean(reader["IsDuplicate"]),
                    PayloadJson = reader["PayloadJson"]?.ToString() ?? "{}"
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import stage lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load leave/reimbursement import stage rows.", ex);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.LeaveReimbursementImportStage', 'U') is null
                           begin
                               create table dbo.LeaveReimbursementImportStage
                               (
                                   SessionId uniqueidentifier not null,
                                   RowNumber int not null,
                                   EmployeeCode nvarchar(100) not null,
                                   ValidationStatus nvarchar(50) not null,
                                   ValidationMessage nvarchar(1000) not null,
                                   IsDuplicate bit not null default(0),
                                   PayloadJson nvarchar(max) not null,
                                   constraint PK_LeaveReimbursementImportStage primary key (SessionId, RowNumber)
                               );
                           end
                           """;
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}
