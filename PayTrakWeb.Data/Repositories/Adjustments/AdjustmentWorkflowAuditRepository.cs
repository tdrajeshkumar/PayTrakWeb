using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Adjustments;
using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Data.Repositories.Adjustments;

public sealed class AdjustmentWorkflowAuditRepository : IAdjustmentWorkflowAuditRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AdjustmentWorkflowAuditRepository> _logger;

    public AdjustmentWorkflowAuditRepository(IConfiguration configuration, ILogger<AdjustmentWorkflowAuditRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task WriteAsync(AdjustmentWorkflowAuditRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if object_id('dbo.AdjustmentWorkflowAuditLog', 'U') is null
                           begin
                               create table dbo.AdjustmentWorkflowAuditLog
                               (
                                   AuditId bigint identity(1,1) primary key,
                                   OperationId uniqueidentifier not null,
                                   PayGroupId int not null,
                                   WageMonth int not null,
                                   WageYear int not null,
                                   EmployeeCode nvarchar(50) not null,
                                   ComponentCode nvarchar(50) not null,
                                   Amount decimal(18,4) not null,
                                   Remarks nvarchar(500) null,
                                   ActionName nvarchar(100) not null,
                                   ActionBy nvarchar(100) not null,
                                   ActionOn datetime2 not null constraint DF_AdjustmentWorkflowAuditLog_ActionOn default sysutcdatetime(),
                                   Details nvarchar(2000) null
                               );

                               create index IX_AdjustmentWorkflowAuditLog_OperationId
                                   on dbo.AdjustmentWorkflowAuditLog(OperationId, AuditId);
                           end;

                           insert into dbo.AdjustmentWorkflowAuditLog
                           (
                               OperationId,
                               PayGroupId,
                               WageMonth,
                               WageYear,
                               EmployeeCode,
                               ComponentCode,
                               Amount,
                               Remarks,
                               ActionName,
                               ActionBy,
                               Details
                           )
                           values
                           (
                               @OperationId,
                               @PayGroupId,
                               @WageMonth,
                               @WageYear,
                               @EmployeeCode,
                               @ComponentCode,
                               @Amount,
                               @Remarks,
                               @ActionName,
                               @ActionBy,
                               @Details
                           );
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@OperationId", record.OperationId);
            command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
            command.Parameters.AddWithValue("@WageMonth", record.WageMonth);
            command.Parameters.AddWithValue("@WageYear", record.WageYear);
            command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
            command.Parameters.AddWithValue("@ComponentCode", record.ComponentCode);
            command.Parameters.AddWithValue("@Amount", record.Amount);
            command.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(record.Remarks) ? DBNull.Value : record.Remarks.Trim());
            command.Parameters.AddWithValue("@ActionName", record.ActionName);
            command.Parameters.AddWithValue("@ActionBy", record.ActionBy);
            command.Parameters.AddWithValue("@Details", string.IsNullOrWhiteSpace(record.Details) ? DBNull.Value : record.Details);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment workflow audit write failed for operation {OperationId}", record.OperationId);
            throw new DataAccessException("Unable to write adjustment workflow audit.", ex);
        }
    }
}
