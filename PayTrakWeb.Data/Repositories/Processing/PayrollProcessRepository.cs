using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Processing;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models.Processing;

namespace PayTrakWeb.Data.Repositories.Processing;

public sealed class PayrollProcessRepository : IPayrollProcessRepository
{
    private const string ProcessTableName = "EmpToProcess";

    private readonly string _connectionString;
    private readonly ILogger<PayrollProcessRepository> _logger;

    public PayrollProcessRepository(IConfiguration configuration, ILogger<PayrollProcessRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<PayrollOperationalStateRecord> GetOperationalStateAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               cast(1 as bit) as PayGroupExists,
                               pg.Id as PayGroupId,
                               pg.Name as PayGroupName,
                               pg.ShortName as PayGroupShortName,
                               pg.WageDateFrom,
                               pg.WageDateTo,
                               (
                                   select count(1)
                                   from dbo.Employees e
                                   where e.PayGroupId = @PayGroupId
                                     and isnull(e.ActiveStatusId, 0) <> 2
                               ) as ActiveEmployeeCount,
                               (
                                   select count(1)
                                   from dbo.EmpToProcess p
                                   where p.PayGroupId = @PayGroupId
                               ) as SelectedEmployeeCount,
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
                               ) as TemporaryTaxRows
                           from dbo.PayGroupMaster pg
                           where pg.Id = @PayGroupId;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection)
            {
                CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
            };
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return new PayrollOperationalStateRecord();
            }

            return new PayrollOperationalStateRecord
            {
                PayGroupExists = ReadBoolean(reader, "PayGroupExists"),
                PayGroupId = ReadInt32(reader, "PayGroupId"),
                PayGroupName = reader["PayGroupName"]?.ToString() ?? string.Empty,
                PayGroupShortName = reader["PayGroupShortName"]?.ToString() ?? string.Empty,
                WageFromDate = ReadDateTime(reader, "WageDateFrom"),
                WageToDate = ReadDateTime(reader, "WageDateTo"),
                ActiveEmployeeCount = ReadInt32(reader, "ActiveEmployeeCount"),
                SelectedEmployeeCount = ReadInt32(reader, "SelectedEmployeeCount"),
                TemporaryPayrollRows = ReadInt32(reader, "TemporaryPayrollRows"),
                TemporaryTaxRows = ReadInt32(reader, "TemporaryTaxRows")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll operational state lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load payroll processing readiness.", ex);
        }
    }

    public async Task<PayrollLaunchReadinessRecord> GetLaunchReadinessAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            var periodScope = await LoadPayPeriodScopeAsync(connection, payGroupId, cancellationToken).ConfigureAwait(false);
            var selectedEmployeeCount = await LoadSelectedEmployeeCountAsync(connection, payGroupId, cancellationToken).ConfigureAwait(false);
            var processedSelectionCount = await LoadProcessedSelectionCountAsync(connection, payGroupId, cancellationToken).ConfigureAwait(false);

            var globalLockAcquired = false;
            var payGroupLockAcquired = false;
            try
            {
                globalLockAcquired = await TryAcquireLockAsync(connection, "PayrollProcess:GlobalEngine", cancellationToken).ConfigureAwait(false);
                if (globalLockAcquired)
                {
                    payGroupLockAcquired = await TryAcquireLockAsync(
                        connection,
                        BuildPayGroupPeriodResource(payGroupId, periodScope),
                        cancellationToken).ConfigureAwait(false);
                }
            }
            finally
            {
                if (payGroupLockAcquired)
                {
                    await ReleaseLockAsync(connection, BuildPayGroupPeriodResource(payGroupId, periodScope), cancellationToken).ConfigureAwait(false);
                }

                if (globalLockAcquired)
                {
                    await ReleaseLockAsync(connection, "PayrollProcess:GlobalEngine", cancellationToken).ConfigureAwait(false);
                }
            }

            return new PayrollLaunchReadinessRecord
            {
                PayGroupExists = true,
                PayGroupId = payGroupId,
                WageFromDate = periodScope.WageFromDate,
                WageToDate = periodScope.WageToDate,
                SelectedEmployeeCount = selectedEmployeeCount,
                ProcessedSelectionCount = processedSelectionCount,
                CanAcquireGlobalLock = globalLockAcquired,
                CanAcquirePayGroupLock = payGroupLockAcquired
            };
        }
        catch (DataAccessException ex) when (IsMissingPayGroupScope(ex))
        {
            return new PayrollLaunchReadinessRecord();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll process launch readiness lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to validate payroll processing launch readiness.", ex);
        }
    }

    public async Task<IReadOnlyList<PayrollProcessEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        string? searchText,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               e.Id,
                               e.EmpCode,
                               e.Name,
                               cast(case when p.EmpCode is null then 0 else 1 end as bit) as IsSelected
                           from dbo.Employees e
                           left join dbo.EmpToProcess p
                               on p.PayGroupId = e.PayGroupId
                              and p.EmpCode = e.EmpCode
                           where e.PayGroupId = @PayGroupId
                             and isnull(e.ActiveStatusId, 0) <> 2
                             and (
                                 @SearchText = ''
                                 or e.EmpCode like '%' + @SearchText + '%'
                                 or e.Name like '%' + @SearchText + '%'
                             )
                           order by e.EmpCode;
                           """;

        try
        {
            var result = new List<PayrollProcessEmployeeRecord>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@SearchText", (searchText ?? string.Empty).Trim());

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new PayrollProcessEmployeeRecord
                {
                    Id = ReadInt32(reader, "Id"),
                    EmployeeCode = reader["EmpCode"]?.ToString() ?? string.Empty,
                    EmployeeName = reader["Name"]?.ToString() ?? string.Empty,
                    IsSelected = ReadBoolean(reader, "IsSelected")
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll process employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for payroll processing.", ex);
        }
    }

    public async Task<IReadOnlyList<PayrollProcessEmployeeRecord>> LoadSelectedEmployeesAsync(
        int payGroupId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               e.Id,
                               p.EmpCode,
                               e.Name,
                               cast(1 as bit) as IsSelected
                           from dbo.EmpToProcess p
                           inner join dbo.Employees e
                               on e.EmpCode = p.EmpCode
                              and e.PayGroupId = p.PayGroupId
                           where p.PayGroupId = @PayGroupId
                           order by p.EmpCode;
                           """;

        try
        {
            var result = new List<PayrollProcessEmployeeRecord>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new PayrollProcessEmployeeRecord
                {
                    Id = ReadInt32(reader, "Id"),
                    EmployeeCode = reader["EmpCode"]?.ToString() ?? string.Empty,
                    EmployeeName = reader["Name"]?.ToString() ?? string.Empty,
                    IsSelected = true
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll process selected employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load saved employee selections.", ex);
        }
    }

    public async Task SaveSelectedEmployeesAsync(
        int payGroupId,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                await using (var deleteCommand = new SqlCommand(
                                 $"delete from {ProcessTableName} where PayGroupId = @PayGroupId",
                                 connection,
                                 transaction))
                {
                    deleteCommand.Parameters.AddWithValue("@PayGroupId", payGroupId);
                    await deleteCommand.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                }

                foreach (var employeeCode in employeeCodes)
                {
                    await using var insertCommand = new SqlCommand(
                        $"insert into {ProcessTableName} (PayGroupId, EmpCode) values (@PayGroupId, @EmpCode)",
                        connection,
                        transaction);
                    insertCommand.Parameters.AddWithValue("@PayGroupId", payGroupId);
                    insertCommand.Parameters.AddWithValue("@EmpCode", employeeCode);
                    await insertCommand.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                }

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
            _logger.LogError(ex, "Payroll process employee selection save failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to save payroll process employee selection.", ex);
        }
    }

    public async Task ClearSelectedEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(
                $"delete from {ProcessTableName} where PayGroupId = @PayGroupId",
                connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll process employee selection clear failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to clear payroll process employee selection.", ex);
        }
    }

    public async Task ExecutePayrollProcessAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            await AcquireLockAsync(connection, "PayrollProcess:GlobalEngine", cancellationToken).ConfigureAwait(false);
            var periodScope = await LoadPayPeriodScopeAsync(connection, payGroupId, cancellationToken).ConfigureAwait(false);
            var payGroupResource = BuildPayGroupPeriodResource(payGroupId, periodScope);
            await AcquireLockAsync(connection, payGroupResource, cancellationToken).ConfigureAwait(false);

            try
            {
                await using var command = new SqlCommand("InitiatePayrollProcess", connection)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
                };
                command.Parameters.AddWithValue("@PaygroupId", payGroupId);
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                await ReleaseLockAsync(connection, payGroupResource, cancellationToken).ConfigureAwait(false);
                await ReleaseLockAsync(connection, "PayrollProcess:GlobalEngine", cancellationToken).ConfigureAwait(false);
            }
        }
        catch (DataAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll process execution failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to execute payroll process.", ex);
        }
    }

    private static async Task<(DateTime WageFromDate, DateTime WageToDate)> LoadPayPeriodScopeAsync(
        SqlConnection connection,
        int payGroupId,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           select top (1)
                               WageDateFrom,
                               WageDateTo
                           from dbo.PayGroupMaster
                           where Id = @PayGroupId;
                           """;

        await using var command = new SqlCommand(sql, connection)
        {
            CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new DataAccessException("Unable to resolve pay group wage period for payroll processing.");
        }

        var wageFromDate = ReadDateTime(reader, "WageDateFrom");
        var wageToDate = ReadDateTime(reader, "WageDateTo");
        if (wageFromDate == DateTime.MinValue || wageToDate == DateTime.MinValue)
        {
            throw new DataAccessException("Selected pay group does not have a valid wage period.");
        }

        return (wageFromDate, wageToDate);
    }

    private static async Task<int> LoadSelectedEmployeeCountAsync(
        SqlConnection connection,
        int payGroupId,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           select count(1)
                           from dbo.EmpToProcess
                           where PayGroupId = @PayGroupId;
                           """;

        await using var command = new SqlCommand(sql, connection)
        {
            CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return result == DBNull.Value || result is null ? 0 : Convert.ToInt32(result);
    }

    private static async Task<int> LoadProcessedSelectionCountAsync(
        SqlConnection connection,
        int payGroupId,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           select count(1)
                           from dbo.EmpToProcess
                           where PayGroupId = @PayGroupId
                             and ProcessedTime is not null;
                           """;

        await using var command = new SqlCommand(sql, connection)
        {
            CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return result == DBNull.Value || result is null ? 0 : Convert.ToInt32(result);
    }

    private static string BuildPayGroupPeriodResource(int payGroupId, (DateTime WageFromDate, DateTime WageToDate) periodScope)
    {
        return $"PayrollProcess:PayGroup:{payGroupId}:Period:{periodScope.WageFromDate:yyyyMMdd}:{periodScope.WageToDate:yyyyMMdd}";
    }

    private static async Task AcquireLockAsync(SqlConnection connection, string resource, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand("sp_getapplock", connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = OperationalSqlPolicy.ApplicationLockCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@Resource", resource);
        command.Parameters.AddWithValue("@LockMode", OperationalSqlPolicy.ExclusiveLockMode);
        command.Parameters.AddWithValue("@LockOwner", OperationalSqlPolicy.SessionLockOwner);
        command.Parameters.AddWithValue("@LockTimeout", OperationalSqlPolicy.ImmediateApplicationLockTimeoutMilliseconds);

        var resultParameter = command.Parameters.Add("@Result", SqlDbType.Int);
        resultParameter.Direction = ParameterDirection.ReturnValue;

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        var lockResult = Convert.ToInt32(resultParameter.Value);
        if (lockResult < 0)
        {
            throw new DataAccessException("Payroll processing is already running and launch is blocked.");
        }
    }

    private static async Task<bool> TryAcquireLockAsync(SqlConnection connection, string resource, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand("sp_getapplock", connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = OperationalSqlPolicy.ApplicationLockCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@Resource", resource);
        command.Parameters.AddWithValue("@LockMode", OperationalSqlPolicy.ExclusiveLockMode);
        command.Parameters.AddWithValue("@LockOwner", OperationalSqlPolicy.SessionLockOwner);
        command.Parameters.AddWithValue("@LockTimeout", OperationalSqlPolicy.ImmediateApplicationLockTimeoutMilliseconds);

        var resultParameter = command.Parameters.Add("@Result", SqlDbType.Int);
        resultParameter.Direction = ParameterDirection.ReturnValue;

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        return Convert.ToInt32(resultParameter.Value) >= 0;
    }

    private static async Task ReleaseLockAsync(SqlConnection connection, string resource, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand("sp_releaseapplock", connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = OperationalSqlPolicy.ApplicationLockCommandTimeoutSeconds
        };
        command.Parameters.AddWithValue("@Resource", resource);
        command.Parameters.AddWithValue("@LockOwner", OperationalSqlPolicy.SessionLockOwner);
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

    private static bool IsMissingPayGroupScope(DataAccessException ex)
    {
        return ex.Message.Contains("resolve pay group wage period", StringComparison.OrdinalIgnoreCase)
               || ex.Message.Contains("valid wage period", StringComparison.OrdinalIgnoreCase);
    }
}
