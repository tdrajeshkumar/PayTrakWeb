using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.RevokeProcess;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models.RevokeProcess;

namespace PayTrakWeb.Data.Repositories.RevokeProcess;

public sealed class RevokeProcessRepository : IRevokeProcessRepository
{
    private readonly string _connectionString;
    private readonly ILogger<RevokeProcessRepository> _logger;

    public RevokeProcessRepository(IConfiguration configuration, ILogger<RevokeProcessRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<RevokeReadinessSummaryRecord> GetReadinessSummaryAsync(
        RevokeProcessContextRecord context,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               cast(1 as bit) as PayGroupExists,
                               pg.Name as PayGroupName,
                               pg.ShortName as PayGroupShortName,
                               pg.WageDateFrom,
                               pg.WageDateTo,
                               dateadd(month, -1, cast(pg.WageDateFrom as date)) as ReopenWageFromDate,
                               eomonth(dateadd(month, -1, cast(pg.WageDateFrom as date))) as ReopenWageToDate,
                               fy.FYStartDate,
                               fy.FYEndDate,
                               (
                                   select count(1)
                                   from dbo.FinalPaySheet f
                                   where f.WagePeriodStartDate = dateadd(month, -1, cast(pg.WageDateFrom as date))
                                     and f.WagePeriodEndDate = eomonth(dateadd(month, -1, cast(pg.WageDateFrom as date)))
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = f.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as FinalPayrollRowCount,
                               (
                                   select count(1)
                                   from dbo.FinalTaxRegister f
                                   where f.WagePeriodStartDate = dateadd(month, -1, cast(pg.WageDateFrom as date))
                                     and f.WagePeriodEndDate = eomonth(dateadd(month, -1, cast(pg.WageDateFrom as date)))
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = f.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as FinalTaxRowCount,
                               (
                                   select count(1)
                                   from dbo.TemporarySalaryPaySheet t
                                   where t.WagePeriodStartDate = dateadd(month, -1, cast(pg.WageDateFrom as date))
                                     and t.WagePeriodEndDate = eomonth(dateadd(month, -1, cast(pg.WageDateFrom as date)))
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = t.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as TemporaryPayrollRowCount,
                               (
                                   select count(1)
                                   from dbo.TaxRegister t
                                   where t.WagePeriodStartDate = dateadd(month, -1, cast(pg.WageDateFrom as date))
                                     and t.WagePeriodEndDate = eomonth(dateadd(month, -1, cast(pg.WageDateFrom as date)))
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = t.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as TemporaryTaxRowCount
                           from dbo.PayGroupMaster pg
                           outer apply
                           (
                               select top (1) FYStartDate, FYEndDate
                               from dbo.FinancialYear
                               where IsActive = 1
                               order by FYStartDate desc
                           ) fy
                           where pg.Id = @PayGroupId;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection)
            {
                CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
            };
            command.Parameters.AddWithValue("@PayGroupId", context.PayGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return new RevokeReadinessSummaryRecord();
            }

            return new RevokeReadinessSummaryRecord
            {
                PayGroupExists = ReadBoolean(reader, "PayGroupExists"),
                PayGroupName = reader["PayGroupName"]?.ToString() ?? string.Empty,
                PayGroupShortName = reader["PayGroupShortName"]?.ToString() ?? string.Empty,
                WageFromDate = ReadDateTime(reader, "WageDateFrom"),
                WageToDate = ReadDateTime(reader, "WageDateTo"),
                ReopenWageFromDate = ReadDateTime(reader, "ReopenWageFromDate"),
                ReopenWageToDate = ReadDateTime(reader, "ReopenWageToDate"),
                FinancialYearStartDate = ReadDateTime(reader, "FYStartDate"),
                FinancialYearEndDate = ReadDateTime(reader, "FYEndDate"),
                FinalPayrollRowCount = ReadInt32(reader, "FinalPayrollRowCount"),
                FinalTaxRowCount = ReadInt32(reader, "FinalTaxRowCount"),
                TemporaryPayrollRowCount = ReadInt32(reader, "TemporaryPayrollRowCount"),
                TemporaryTaxRowCount = ReadInt32(reader, "TemporaryTaxRowCount")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Revoke readiness lookup failed for pay group {PayGroupId}", context.PayGroupId);
            throw new DataAccessException("Unable to load reopen payroll readiness.", ex);
        }
    }

    public async Task ExecuteReopenAsync(
        RevokeProcessContextRecord context,
        RevokeReadinessSummaryRecord summary,
        RevokeProcessAuditRecord audit,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureAuditTableAsync(cancellationToken).ConfigureAwait(false);

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                await AcquireReopenLockAsync(connection, transaction, context.PayGroupId, summary, cancellationToken).ConfigureAwait(false);
                await ExecuteRevokeProcedureAsync(connection, transaction, "revokedPaySheet", summary, context.PayGroupId, cancellationToken).ConfigureAwait(false);
                await ExecuteRevokeProcedureAsync(connection, transaction, "RevokedTaxSheet", summary, context.PayGroupId, cancellationToken).ConfigureAwait(false);
                await ExecuteRevokeProcedureAsync(connection, transaction, "RevokedPayGroup", summary, context.PayGroupId, cancellationToken).ConfigureAwait(false);
                await WriteAuditAsync(connection, transaction, audit, cancellationToken).ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Reopen payroll execution failed for pay group {PayGroupId}", context.PayGroupId);
            throw new DataAccessException("Unable to reopen finalized payroll period.", ex);
        }
    }

    public async Task WriteAuditAsync(RevokeProcessAuditRecord audit, CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureAuditTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(connection, null, audit, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Revoke process audit write failed for operation {OperationId}", audit.OperationId);
            throw new DataAccessException("Unable to write reopen payroll audit.", ex);
        }
    }

    private static async Task AcquireReopenLockAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int payGroupId,
        RevokeReadinessSummaryRecord summary,
        CancellationToken cancellationToken)
    {
        var resource = $"RevokeProcess:PayGroup:{payGroupId}:CurrentPeriod:{summary.WageFromDate:yyyyMMdd}:{summary.WageToDate:yyyyMMdd}:Reopen:{summary.ReopenWageFromDate:yyyyMMdd}:{summary.ReopenWageToDate:yyyyMMdd}";

        await using var command = new SqlCommand("sp_getapplock", connection, transaction)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = OperationalSqlPolicy.ApplicationLockCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@Resource", resource);
        command.Parameters.AddWithValue("@LockMode", OperationalSqlPolicy.ExclusiveLockMode);
        command.Parameters.AddWithValue("@LockOwner", OperationalSqlPolicy.TransactionLockOwner);
        command.Parameters.AddWithValue("@LockTimeout", OperationalSqlPolicy.ImmediateApplicationLockTimeoutMilliseconds);

        var resultParameter = command.Parameters.Add("@Result", SqlDbType.Int);
        resultParameter.Direction = ParameterDirection.ReturnValue;

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        var lockResult = Convert.ToInt32(resultParameter.Value);
        if (lockResult < 0)
        {
            throw new DataAccessException("Payroll reopen is already running for this pay group and wage period.");
        }
    }

    private static async Task ExecuteRevokeProcedureAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string procedureName,
        RevokeReadinessSummaryRecord summary,
        int payGroupId,
        CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand(procedureName, connection, transaction)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@FYStartDate", summary.FinancialYearStartDate);
        command.Parameters.AddWithValue("@FYEndDate", summary.FinancialYearEndDate);
        command.Parameters.AddWithValue("@WagePeriodStartDate", summary.WageFromDate);
        command.Parameters.AddWithValue("@WagePeriodEndDate", summary.WageToDate);
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task WriteAuditAsync(
        SqlConnection connection,
        SqlTransaction? transaction,
        RevokeProcessAuditRecord audit,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           insert into dbo.RevokeProcessAuditLog
                           (
                               OperationId, PayGroupId, WageMonth, WageYear,
                               CurrentWagePeriodStartDate, CurrentWagePeriodEndDate,
                               ReopenedWagePeriodStartDate, ReopenedWagePeriodEndDate,
                               ActionName, ActionBy, RevokeReason, Success, Details,
                               FinalPayrollRowCount, FinalTaxRowCount
                           )
                           values
                           (
                               @OperationId, @PayGroupId, @WageMonth, @WageYear,
                               @CurrentWagePeriodStartDate, @CurrentWagePeriodEndDate,
                               @ReopenedWagePeriodStartDate, @ReopenedWagePeriodEndDate,
                               @ActionName, @ActionBy, @RevokeReason, @Success, @Details,
                               @FinalPayrollRowCount, @FinalTaxRowCount
                           );
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@OperationId", audit.OperationId);
        command.Parameters.AddWithValue("@PayGroupId", audit.PayGroupId);
        command.Parameters.AddWithValue("@WageMonth", audit.WageMonth);
        command.Parameters.AddWithValue("@WageYear", audit.WageYear);
        command.Parameters.AddWithValue("@CurrentWagePeriodStartDate", audit.CurrentWagePeriodStartDate);
        command.Parameters.AddWithValue("@CurrentWagePeriodEndDate", audit.CurrentWagePeriodEndDate);
        command.Parameters.AddWithValue("@ReopenedWagePeriodStartDate", audit.ReopenedWagePeriodStartDate);
        command.Parameters.AddWithValue("@ReopenedWagePeriodEndDate", audit.ReopenedWagePeriodEndDate);
        command.Parameters.AddWithValue("@ActionName", audit.ActionName);
        command.Parameters.AddWithValue("@ActionBy", audit.ActionBy);
        command.Parameters.AddWithValue("@RevokeReason", audit.RevokeReason);
        command.Parameters.AddWithValue("@Success", audit.Success);
        command.Parameters.AddWithValue("@Details", string.IsNullOrWhiteSpace(audit.Details) ? DBNull.Value : audit.Details);
        command.Parameters.AddWithValue("@FinalPayrollRowCount", audit.FinalPayrollRowCount);
        command.Parameters.AddWithValue("@FinalTaxRowCount", audit.FinalTaxRowCount);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureAuditTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.RevokeProcessAuditLog', 'U') is null
                           begin
                               create table dbo.RevokeProcessAuditLog
                               (
                                   AuditId bigint identity(1,1) primary key,
                                   OperationId uniqueidentifier not null,
                                   PayGroupId int not null,
                                   WageMonth int not null,
                                   WageYear int not null,
                                   CurrentWagePeriodStartDate date not null,
                                   CurrentWagePeriodEndDate date not null,
                                   ReopenedWagePeriodStartDate date not null,
                                   ReopenedWagePeriodEndDate date not null,
                                   ActionName nvarchar(100) not null,
                                   ActionBy nvarchar(100) not null,
                                   ActionOn datetime2 not null constraint DF_RevokeProcessAuditLog_ActionOn default sysutcdatetime(),
                                   RevokeReason nvarchar(1000) not null,
                                   Success bit not null,
                                   Details nvarchar(max) null,
                                   FinalPayrollRowCount int not null,
                                   FinalTaxRowCount int not null
                               );

                               create index IX_RevokeProcessAuditLog_OperationId
                                   on dbo.RevokeProcessAuditLog(OperationId, AuditId);

                               create index IX_RevokeProcessAuditLog_PayGroupPeriod
                                   on dbo.RevokeProcessAuditLog(PayGroupId, WageYear, WageMonth, AuditId);
                           end;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static bool ReadBoolean(SqlDataReader reader, string name)
    {
        return reader[name] != DBNull.Value && Convert.ToBoolean(reader[name]);
    }

    private static int ReadInt32(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToInt32(reader[name]);
    }

    private static DateTime ReadDateTime(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader[name]);
    }
}
