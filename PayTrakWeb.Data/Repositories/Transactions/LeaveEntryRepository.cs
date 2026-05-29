using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Repositories.Transactions;

public sealed class LeaveEntryRepository : ILeaveEntryRepository
{
    private readonly string _connectionString;
    private readonly ILogger<LeaveEntryRepository> _logger;

    public LeaveEntryRepository(IConfiguration configuration, ILogger<LeaveEntryRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<LeaveEntryLookupRecord> GetLookupsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  ShortName,
                                  Name
                           from dbo.LeaveTypeMaster
                           order by ShortName;
                           """;

        try
        {
            var leaveTypes = new List<LeaveTypeRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                leaveTypes.Add(new LeaveTypeRecord
                {
                    Id = ReadInt32(reader, "Id"),
                    Code = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                    Name = reader["Name"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return new LeaveEntryLookupRecord { LeaveTypes = leaveTypes };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry lookup load failed");
            throw new DataAccessException("Unable to load leave entry lookups.", ex);
        }
    }

    public async Task<LeaveEntryPayGroupPeriodRecord> GetPayGroupPeriodAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  Name,
                                  ShortName,
                                  WageDateFrom,
                                  WageDateTo
                           from dbo.PayGroupMaster
                           where Id = @PayGroupId;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return new LeaveEntryPayGroupPeriodRecord();
            }

            return new LeaveEntryPayGroupPeriodRecord
            {
                Exists = true,
                PayGroupId = ReadInt32(reader, "Id"),
                PayGroupName = reader["Name"]?.ToString()?.Trim() ?? string.Empty,
                PayGroupShortName = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                WageDateFrom = ReadDateTime(reader, "WageDateFrom"),
                WageDateTo = ReadDateTime(reader, "WageDateTo")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry pay group period lookup failed for {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load pay group wage period.", ex);
        }
    }

    public async Task<LeaveEntryEmployeeRecord?> GetEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select top (1)
                                  EmpCode,
                                  ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName,
                                  PayGroupId
                           from dbo.Employees
                           where EmpCode = @EmployeeCode
                             and PayGroupId = @PayGroupId;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return null;
            }

            return new LeaveEntryEmployeeRecord
            {
                Exists = true,
                EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
                EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty,
                PayGroupId = ReadInt32(reader, "PayGroupId")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry employee lookup failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to validate leave entry employee.", ex);
        }
    }

    public async Task<IReadOnlyList<LeaveEntryRowRecord>> GetEntriesAsync(
        int payGroupId,
        string? employeeCode,
        int? leaveTypeId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select top (200)
                                  le.Id,
                                  cast('StandardLeave' as varchar(30)) as Mode,
                                  le.EmpCode,
                                  ltrim(rtrim(concat(isnull(e.Name, ''), ' ', isnull(e.MiddleName, ''), ' ', isnull(e.LastName, '')))) as EmployeeName,
                                  le.LEAVE_TYPE as LeaveTypeId,
                                  lt.ShortName as LeaveTypeCode,
                                  lt.Name as LeaveTypeName,
                                  le.FromDate,
                                  le.ToDate,
                                  le.TotalDays,
                                  le.ReasonForLeave as Reason,
                                  le.WageDateFrom,
                                  le.WageDateTo
                           from dbo.LeaveEntry le
                           inner join dbo.LeaveTypeMaster lt on lt.Id = le.LEAVE_TYPE
                           left join dbo.Employees e on e.EmpCode = le.EmpCode and e.PayGroupId = le.PayGroupId
                           where le.PayGroupId = @PayGroupId
                             and le.WageDateFrom = @WageDateFrom
                             and le.WageDateTo = @WageDateTo
                             and (@EmployeeCode is null or le.EmpCode = @EmployeeCode)
                             and (@LeaveTypeId is null or le.LEAVE_TYPE = @LeaveTypeId)
                           union all
                           select top (200)
                                  lop.Id,
                                  cast('LossOfPay' as varchar(30)) as Mode,
                                  lop.EmpCode,
                                  ltrim(rtrim(concat(isnull(e.Name, ''), ' ', isnull(e.MiddleName, ''), ' ', isnull(e.LastName, '')))) as EmployeeName,
                                  lop.LEAVE_TYPE as LeaveTypeId,
                                  lt.ShortName as LeaveTypeCode,
                                  lt.Name as LeaveTypeName,
                                  lop.FROM_DATE as FromDate,
                                  lop.TO_DATE as ToDate,
                                  lop.LOP_DAYS as TotalDays,
                                  cast('' as nvarchar(max)) as Reason,
                                  lop.WageDateFrom,
                                  lop.WageDateTo
                           from dbo.LossOfPay lop
                           inner join dbo.LeaveTypeMaster lt on lt.Id = lop.LEAVE_TYPE
                           left join dbo.Employees e on e.EmpCode = lop.EmpCode and e.PayGroupId = lop.PayGroupId
                           where lop.PayGroupId = @PayGroupId
                             and lop.WageDateFrom = @WageDateFrom
                             and lop.WageDateTo = @WageDateTo
                             and isnull(lop.IsToBeDeleted, 0) = 0
                             and isnull(lop.IsDeleted, 0) = 0
                             and (@EmployeeCode is null or lop.EmpCode = @EmployeeCode)
                             and (@LeaveTypeId is null or lop.LEAVE_TYPE = @LeaveTypeId)
                           order by FromDate desc, EmpCode;
                           """;

        try
        {
            var rows = new List<LeaveEntryRowRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection)
            {
                CommandTimeout = OperationalSqlPolicy.LongRunningCommandTimeoutSeconds
            };
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@WageDateFrom", wageDateFrom.Date);
            command.Parameters.AddWithValue("@WageDateTo", wageDateTo.Date);
            command.Parameters.AddWithValue("@EmployeeCode", string.IsNullOrWhiteSpace(employeeCode) ? DBNull.Value : employeeCode.Trim());
            command.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId.HasValue && leaveTypeId.Value > 0 ? leaveTypeId.Value : DBNull.Value);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new LeaveEntryRowRecord
                {
                    Id = ReadInt32(reader, "Id"),
                    Mode = reader["Mode"]?.ToString() ?? string.Empty,
                    EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty,
                    LeaveTypeCode = reader["LeaveTypeCode"]?.ToString()?.Trim() ?? string.Empty,
                    LeaveTypeName = reader["LeaveTypeName"]?.ToString()?.Trim() ?? string.Empty,
                    FromDate = ReadDateTime(reader, "FromDate"),
                    ToDate = ReadDateTime(reader, "ToDate"),
                    TotalDays = ReadDecimal(reader, "TotalDays"),
                    Reason = reader["Reason"]?.ToString()?.Trim() ?? string.Empty,
                    WageDateFrom = ReadDateTime(reader, "WageDateFrom"),
                    WageDateTo = ReadDateTime(reader, "WageDateTo")
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry row lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load leave entries.", ex);
        }
    }

    public async Task<bool> HasLossOfPayOverlapAsync(
        string employeeCode,
        int payGroupId,
        DateTime fromDate,
        DateTime toDate,
        int excludeId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select count(1)
                           from dbo.LossOfPay
                           where EmpCode = @EmployeeCode
                             and PayGroupId = @PayGroupId
                             and isnull(IsToBeDeleted, 0) = 0
                             and isnull(IsDeleted, 0) = 0
                             and @FromDate <= TO_DATE
                             and @ToDate >= FROM_DATE
                             and (@ExcludeId <= 0 or Id <> @ExcludeId);
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@FromDate", fromDate.Date);
            command.Parameters.AddWithValue("@ToDate", toDate.Date);
            command.Parameters.AddWithValue("@ExcludeId", excludeId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            var count = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0);
            return count > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LOP overlap validation failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to validate overlapping loss of pay entries.", ex);
        }
    }

    public Task<int> InsertStandardLeaveAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           insert into dbo.LeaveEntry
                           (
                               EmpCode, LEAVE_TYPE, CoffDate, FromDate, ToDate,
                               TotalDays, ReasonForLeave, CreatedOn, CreatedBy,
                               Balance, WageDateFrom, WageDateTo, PayGroupId
                           )
                           output inserted.Id
                           values
                           (
                               @EmployeeCode, @LeaveTypeId, @CompOffDate, @FromDate, @ToDate,
                               @TotalDays, @Reason, getdate(), @UserName,
                               @Balance, @WageDateFrom, @WageDateTo, @PayGroupId
                           );
                           """;

        return ExecuteInsertAsync(sql, record, cancellationToken);
    }

    public Task UpdateStandardLeaveAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           update dbo.LeaveEntry
                           set EmpCode = @EmployeeCode,
                               LEAVE_TYPE = @LeaveTypeId,
                               CoffDate = @CompOffDate,
                               FromDate = @FromDate,
                               ToDate = @ToDate,
                               TotalDays = @TotalDays,
                               ReasonForLeave = @Reason,
                               Balance = @Balance,
                               WageDateFrom = @WageDateFrom,
                               WageDateTo = @WageDateTo,
                               PayGroupId = @PayGroupId
                           where Id = @Id;
                           """;

        return ExecuteNonQueryAsync(sql, record, "standard leave update", cancellationToken);
    }

    public Task<int> InsertLossOfPayAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           insert into dbo.LossOfPay
                           (
                               EmpCode, LEAVE_TYPE, FROM_DATE, TO_DATE, LOP_DAYS,
                               WORKED_DATE, PAY_DATE, WageDateFrom, WageDateTo,
                               PayGroupId, IsClosed
                           )
                           output inserted.Id
                           values
                           (
                               @EmployeeCode, @LeaveTypeId, @FromDate, @ToDate, @TotalDays,
                               @WageDateTo, @WageDateTo, @WageDateFrom, @WageDateTo,
                               @PayGroupId, 0
                           );
                           """;

        return ExecuteInsertAsync(sql, record, cancellationToken);
    }

    public Task UpdateLossOfPayAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           update dbo.LossOfPay
                           set EmpCode = @EmployeeCode,
                               LEAVE_TYPE = @LeaveTypeId,
                               FROM_DATE = @FromDate,
                               TO_DATE = @ToDate,
                               LOP_DAYS = @TotalDays,
                               WORKED_DATE = @WageDateTo,
                               PAY_DATE = @WageDateTo,
                               WageDateFrom = @WageDateFrom,
                               WageDateTo = @WageDateTo,
                               PayGroupId = @PayGroupId
                           where Id = @Id;
                           """;

        return ExecuteNonQueryAsync(sql, record, "loss of pay update", cancellationToken);
    }

    public async Task WriteAuditAsync(LeaveEntryAuditRecord record, CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureAuditTableAsync(cancellationToken).ConfigureAwait(false);

            const string sql = """
                               insert into dbo.LeaveEntryAuditLog
                               (
                                   OperationId, PayGroupId, EmployeeCode, LeaveTypeId, LeaveTypeCode,
                                   FromDate, ToDate, TotalDays, WageDateFrom, WageDateTo,
                                   ActionName, ActionBy, Success, Details
                               )
                               values
                               (
                                   @OperationId, @PayGroupId, @EmployeeCode, @LeaveTypeId, @LeaveTypeCode,
                                   @FromDate, @ToDate, @TotalDays, @WageDateFrom, @WageDateTo,
                                   @ActionName, @ActionBy, @Success, @Details
                               );
                               """;

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@OperationId", record.OperationId);
            command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
            command.Parameters.AddWithValue("@LeaveTypeId", record.LeaveTypeId);
            command.Parameters.AddWithValue("@LeaveTypeCode", record.LeaveTypeCode);
            command.Parameters.AddWithValue("@FromDate", record.FromDate.Date);
            command.Parameters.AddWithValue("@ToDate", record.ToDate.Date);
            command.Parameters.AddWithValue("@TotalDays", record.TotalDays);
            command.Parameters.AddWithValue("@WageDateFrom", record.WageDateFrom.Date);
            command.Parameters.AddWithValue("@WageDateTo", record.WageDateTo.Date);
            command.Parameters.AddWithValue("@ActionName", record.ActionName);
            command.Parameters.AddWithValue("@ActionBy", record.ActionBy);
            command.Parameters.AddWithValue("@Success", record.Success);
            command.Parameters.AddWithValue("@Details", string.IsNullOrWhiteSpace(record.Details) ? DBNull.Value : record.Details);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry audit write failed for operation {OperationId}", record.OperationId);
            throw new DataAccessException("Unable to write leave entry audit.", ex);
        }
    }

    private async Task<int> ExecuteInsertAsync(string sql, LeaveEntrySaveRecord record, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddSaveParameters(command, record);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry insert failed for {EmployeeCode}", record.EmployeeCode);
            throw new DataAccessException("Unable to save leave entry.", ex);
        }
    }

    private async Task ExecuteNonQueryAsync(string sql, LeaveEntrySaveRecord record, string actionName, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddSaveParameters(command, record);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            var affectedRows = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            if (affectedRows == 0)
            {
                throw new DataAccessException($"No row was found for {actionName}.");
            }
        }
        catch (DataAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave entry {ActionName} failed for {EmployeeCode}", actionName, record.EmployeeCode);
            throw new DataAccessException("Unable to update leave entry.", ex);
        }
    }

    private async Task EnsureAuditTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.LeaveEntryAuditLog', 'U') is null
                           begin
                               create table dbo.LeaveEntryAuditLog
                               (
                                   AuditId bigint identity(1,1) primary key,
                                   OperationId uniqueidentifier not null,
                                   PayGroupId int not null,
                                   EmployeeCode nvarchar(50) not null,
                                   LeaveTypeId int not null,
                                   LeaveTypeCode nvarchar(50) not null,
                                   FromDate date not null,
                                   ToDate date not null,
                                   TotalDays decimal(18, 2) not null,
                                   WageDateFrom date not null,
                                   WageDateTo date not null,
                                   ActionName nvarchar(100) not null,
                                   ActionBy nvarchar(100) not null,
                                   ActionOn datetime2 not null constraint DF_LeaveEntryAuditLog_ActionOn default sysutcdatetime(),
                                   Success bit not null,
                                   Details nvarchar(max) null
                               );

                               create index IX_LeaveEntryAuditLog_OperationId
                                   on dbo.LeaveEntryAuditLog(OperationId, AuditId);

                               create index IX_LeaveEntryAuditLog_PayGroupPeriodEmployee
                                   on dbo.LeaveEntryAuditLog(PayGroupId, WageDateFrom, WageDateTo, EmployeeCode, AuditId);
                           end;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void AddSaveParameters(SqlCommand command, LeaveEntrySaveRecord record)
    {
        command.Parameters.AddWithValue("@Id", record.Id);
        command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
        command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
        command.Parameters.AddWithValue("@LeaveTypeId", record.LeaveTypeId);
        command.Parameters.AddWithValue("@CompOffDate", record.CompOffDate.HasValue ? record.CompOffDate.Value.Date : DBNull.Value);
        command.Parameters.AddWithValue("@FromDate", record.FromDate.Date);
        command.Parameters.AddWithValue("@ToDate", record.ToDate.Date);
        command.Parameters.AddWithValue("@TotalDays", record.TotalDays);
        command.Parameters.AddWithValue("@Reason", string.IsNullOrWhiteSpace(record.Reason) ? DBNull.Value : record.Reason.Trim());
        command.Parameters.AddWithValue("@Balance", record.Balance);
        command.Parameters.AddWithValue("@WageDateFrom", record.WageDateFrom.Date);
        command.Parameters.AddWithValue("@WageDateTo", record.WageDateTo.Date);
        command.Parameters.AddWithValue("@UserName", record.UserName);
    }

    private static int ReadInt32(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToInt32(reader[name]);
    }

    private static decimal ReadDecimal(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToDecimal(reader[name]);
    }

    private static DateTime ReadDateTime(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader[name]);
    }
}
