using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.ConfirmProcess;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models.ConfirmProcess;

namespace PayTrakWeb.Data.Repositories.ConfirmProcess;

public sealed class ConfirmProcessRepository : IConfirmProcessRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ConfirmProcessRepository> _logger;

    public ConfirmProcessRepository(IConfiguration configuration, ILogger<ConfirmProcessRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<ConfirmReadinessSummaryRecord> GetReadinessSummaryAsync(
        ConfirmProcessContextRecord context,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               cast(1 as bit) as PayGroupExists,
                               pg.Name as PayGroupName,
                               pg.ShortName as PayGroupShortName,
                               pg.WageDateFrom,
                               pg.WageDateTo,
                               fy.FYStartDate,
                               fy.FYEndDate,
                               (
                                   select count(1)
                                   from dbo.Employees e
                                   where e.PayGroupId = @PayGroupId
                                     and isnull(e.ActiveStatusId, 0) <> 2
                               ) as ActiveEmployeeCount,
                               (
                                   select count(1)
                                   from dbo.TemporarySalaryPaySheet t
                                   where t.WagePeriodStartDate = pg.WageDateFrom
                                     and t.WagePeriodEndDate = pg.WageDateTo
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = t.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as TemporaryPayrollRows,
                               (
                                   select count(1)
                                   from dbo.TaxRegister t
                                   where t.WagePeriodStartDate = pg.WageDateFrom
                                     and t.WagePeriodEndDate = pg.WageDateTo
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = t.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as TemporaryTaxRows,
                               (
                                   select count(1)
                                   from dbo.FinalPaySheet f
                                   where f.WagePeriodStartDate = pg.WageDateFrom
                                     and f.WagePeriodEndDate = pg.WageDateTo
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = f.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as ExistingFinalPayrollRows,
                               (
                                   select count(1)
                                   from dbo.FinalTaxRegister f
                                   where f.WagePeriodStartDate = pg.WageDateFrom
                                     and f.WagePeriodEndDate = pg.WageDateTo
                                     and exists
                                     (
                                         select 1
                                         from dbo.Employees e
                                         where e.EmpCode = f.EmpCode
                                           and e.PayGroupId = @PayGroupId
                                     )
                               ) as ExistingFinalTaxRows,
                               (
                                   select count(1)
                                   from dbo.Employees e
                                   where e.PayGroupId = @PayGroupId
                                     and isnull(e.ActiveStatusId, 0) <> 2
                                     and not exists
                                     (
                                         select 1
                                         from dbo.TemporarySalaryPaySheet t
                                         where t.EmpCode = e.EmpCode
                                           and t.WagePeriodStartDate = pg.WageDateFrom
                                           and t.WagePeriodEndDate = pg.WageDateTo
                                     )
                               ) as NotProcessedEmployeeCount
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
                return new ConfirmReadinessSummaryRecord();
            }

            return new ConfirmReadinessSummaryRecord
            {
                PayGroupExists = ReadBoolean(reader, "PayGroupExists"),
                PayGroupName = reader["PayGroupName"]?.ToString() ?? string.Empty,
                PayGroupShortName = reader["PayGroupShortName"]?.ToString() ?? string.Empty,
                WageFromDate = ReadDateTime(reader, "WageDateFrom"),
                WageToDate = ReadDateTime(reader, "WageDateTo"),
                FinancialYearStartDate = ReadDateTime(reader, "FYStartDate"),
                FinancialYearEndDate = ReadDateTime(reader, "FYEndDate"),
                ActiveEmployeeCount = ReadInt32(reader, "ActiveEmployeeCount"),
                TemporaryPayrollRows = ReadInt32(reader, "TemporaryPayrollRows"),
                TemporaryTaxRows = ReadInt32(reader, "TemporaryTaxRows"),
                ExistingFinalPayrollRows = ReadInt32(reader, "ExistingFinalPayrollRows"),
                ExistingFinalTaxRows = ReadInt32(reader, "ExistingFinalTaxRows"),
                NotProcessedEmployeeCount = ReadInt32(reader, "NotProcessedEmployeeCount")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Confirm readiness lookup failed for pay group {PayGroupId}", context.PayGroupId);
            throw new DataAccessException("Unable to load confirm process readiness.", ex);
        }
    }

    public async Task ExecuteConfirmAsync(
        ConfirmProcessContextRecord context,
        ConfirmReadinessSummaryRecord summary,
        ConfirmProcessAuditRecord audit,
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
                await AcquireConfirmLockAsync(connection, transaction, context.PayGroupId, summary, cancellationToken).ConfigureAwait(false);
                await ExecuteConfirmProcedureAsync(connection, transaction, "ConfirmPaySheet", summary, context.PayGroupId, cancellationToken).ConfigureAwait(false);
                await ExecuteConfirmProcedureAsync(connection, transaction, "ConfirmTaxSheet", summary, context.PayGroupId, cancellationToken).ConfigureAwait(false);
                await ExecuteConfirmProcedureAsync(connection, transaction, "ConfirmPayGroup", summary, context.PayGroupId, cancellationToken).ConfigureAwait(false);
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
            _logger.LogError(ex, "Confirm process execution failed for pay group {PayGroupId}", context.PayGroupId);
            throw new DataAccessException("Unable to execute confirm process.", ex);
        }
    }

    public async Task WriteAuditAsync(
        ConfirmProcessAuditRecord audit,
        CancellationToken cancellationToken = default)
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
            _logger.LogError(ex, "Confirm process audit write failed for operation {OperationId}", audit.OperationId);
            throw new DataAccessException("Unable to write confirm process audit.", ex);
        }
    }

    private static async Task AcquireConfirmLockAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int payGroupId,
        ConfirmReadinessSummaryRecord summary,
        CancellationToken cancellationToken)
    {
        var resource = $"ConfirmProcess:PayGroup:{payGroupId}:Period:{summary.WageFromDate:yyyyMMdd}:{summary.WageToDate:yyyyMMdd}";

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
            throw new DataAccessException("Confirm process is already running for this pay group and wage period.");
        }
    }

    private static async Task ExecuteConfirmProcedureAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string procedureName,
        ConfirmReadinessSummaryRecord summary,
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
        ConfirmProcessAuditRecord audit,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           insert into dbo.ConfirmProcessAuditLog
                           (
                               OperationId, PayGroupId, WageMonth, WageYear,
                               WagePeriodStartDate, WagePeriodEndDate,
                               ActionName, ActionBy, Success, Details,
                               GrossVarianceCount, ComponentVarianceCount, TaxVarianceCount
                           )
                           values
                           (
                               @OperationId, @PayGroupId, @WageMonth, @WageYear,
                               @WagePeriodStartDate, @WagePeriodEndDate,
                               @ActionName, @ActionBy, @Success, @Details,
                               @GrossVarianceCount, @ComponentVarianceCount, @TaxVarianceCount
                           );
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@OperationId", audit.OperationId);
        command.Parameters.AddWithValue("@PayGroupId", audit.PayGroupId);
        command.Parameters.AddWithValue("@WageMonth", audit.WageMonth);
        command.Parameters.AddWithValue("@WageYear", audit.WageYear);
        command.Parameters.AddWithValue("@WagePeriodStartDate", audit.WagePeriodStartDate);
        command.Parameters.AddWithValue("@WagePeriodEndDate", audit.WagePeriodEndDate);
        command.Parameters.AddWithValue("@ActionName", audit.ActionName);
        command.Parameters.AddWithValue("@ActionBy", audit.ActionBy);
        command.Parameters.AddWithValue("@Success", audit.Success);
        command.Parameters.AddWithValue("@Details", string.IsNullOrWhiteSpace(audit.Details) ? DBNull.Value : audit.Details);
        command.Parameters.AddWithValue("@GrossVarianceCount", audit.GrossVarianceCount);
        command.Parameters.AddWithValue("@ComponentVarianceCount", audit.ComponentVarianceCount);
        command.Parameters.AddWithValue("@TaxVarianceCount", audit.TaxVarianceCount);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureAuditTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.ConfirmProcessAuditLog', 'U') is null
                           begin
                               create table dbo.ConfirmProcessAuditLog
                               (
                                   AuditId bigint identity(1,1) primary key,
                                   OperationId uniqueidentifier not null,
                                   PayGroupId int not null,
                                   WageMonth int not null,
                                   WageYear int not null,
                                   WagePeriodStartDate date not null,
                                   WagePeriodEndDate date not null,
                                   ActionName nvarchar(100) not null,
                                   ActionBy nvarchar(100) not null,
                                   ActionOn datetime2 not null constraint DF_ConfirmProcessAuditLog_ActionOn default sysutcdatetime(),
                                   Success bit not null,
                                   Details nvarchar(max) null,
                                   GrossVarianceCount int not null,
                                   ComponentVarianceCount int not null,
                                   TaxVarianceCount int not null
                               );

                               create index IX_ConfirmProcessAuditLog_OperationId
                                   on dbo.ConfirmProcessAuditLog(OperationId, AuditId);

                               create index IX_ConfirmProcessAuditLog_PayGroupPeriod
                                   on dbo.ConfirmProcessAuditLog(PayGroupId, WageYear, WageMonth, AuditId);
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
