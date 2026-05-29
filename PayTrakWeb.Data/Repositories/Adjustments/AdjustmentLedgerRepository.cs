using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Adjustments;
using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Data.Repositories.Adjustments;

public sealed class AdjustmentLedgerRepository : IAdjustmentLedgerRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AdjustmentLedgerRepository> _logger;

    public AdjustmentLedgerRepository(IConfiguration configuration, ILogger<AdjustmentLedgerRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<PagedDataResult<AdjustmentLedgerRowRecord>> QueryAsync(
        AdjustmentLedgerQueryRecord query,
        CancellationToken cancellationToken = default)
    {
        const string sql = LedgerMetadataSetupSql + LedgerRowsCteSql + """
                           select count(1) as TotalRows
                           from LedgerRows;

                           select
                               AdjustmentId,
                               EmployeeCode,
                               EmployeeName,
                               ComponentCode,
                               ComponentName,
                               Amount,
                               Remarks,
                               SourceTypeId,
                               CreatedBy,
                               CreatedOn,
                               HasConflict,
                               ConflictReason
                           from LedgerRows
                           order by CreatedOn desc, AdjustmentId desc
                           offset @Offset rows fetch next @PageSize rows only;
                           """;

        try
        {
            var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
            var pageSize = query.PageSize <= 0 ? 50 : query.PageSize;
            var offset = (pageNumber - 1) * pageSize;

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", query.PayGroupId);
            command.Parameters.AddWithValue("@WageMonth", query.WageMonth);
            command.Parameters.AddWithValue("@WageYear", query.WageYear);
            command.Parameters.AddWithValue("@ComponentTypeId", query.ComponentTypeId);
            command.Parameters.AddWithValue("@EmployeeCode", string.IsNullOrWhiteSpace(query.EmployeeCode) ? DBNull.Value : query.EmployeeCode.Trim());
            command.Parameters.AddWithValue("@ComponentCode", string.IsNullOrWhiteSpace(query.ComponentCode) ? DBNull.Value : query.ComponentCode.Trim());
            command.Parameters.AddWithValue("@SourceTypeId", query.SourceTypeId.HasValue ? query.SourceTypeId.Value : DBNull.Value);
            command.Parameters.AddWithValue("@Offset", offset);
            command.Parameters.AddWithValue("@PageSize", pageSize);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            var totalRows = 0;
            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                totalRows = Convert.ToInt32(reader["TotalRows"]);
            }

            var rows = new List<AdjustmentLedgerRowRecord>();
            await reader.NextResultAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new AdjustmentLedgerRowRecord
                {
                    AdjustmentId = Convert.ToInt64(reader["AdjustmentId"]),
                    EmployeeCode = reader["EmployeeCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentName = reader["ComponentName"]?.ToString()?.Trim() ?? string.Empty,
                    Amount = reader["Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Amount"]),
                    Remarks = reader["Remarks"]?.ToString(),
                    SourceTypeId = reader["SourceTypeId"] == DBNull.Value ? 1 : Convert.ToInt32(reader["SourceTypeId"]),
                    CreatedBy = reader["CreatedBy"]?.ToString()?.Trim() ?? "legacy",
                    CreatedOn = reader["CreatedOn"] == DBNull.Value ? DateTime.UtcNow : Convert.ToDateTime(reader["CreatedOn"]),
                    HasConflict = reader["HasConflict"] != DBNull.Value && Convert.ToBoolean(reader["HasConflict"]),
                    ConflictReason = reader["ConflictReason"]?.ToString()
                });
            }

            return new PagedDataResult<AdjustmentLedgerRowRecord>
            {
                Rows = rows,
                TotalRows = totalRows
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Adjustment ledger query failed for pay group {PayGroupId}, wage month {WageMonth}, wage year {WageYear}",
                query.PayGroupId,
                query.WageMonth,
                query.WageYear);
            throw new DataAccessException("Unable to load adjustment ledger rows.", ex);
        }
    }

    public async Task<AdjustmentLedgerSummaryRecord> GetSummaryAsync(
        AdjustmentLedgerQueryRecord query,
        CancellationToken cancellationToken = default)
    {
        const string sql = LedgerMetadataSetupSql + LedgerRowsCteSql + """
                           select
                               count(1) as TotalRows,
                               sum(case when SourceTypeId = 1 then 1 else 0 end) as ManualRows,
                               sum(case when SourceTypeId = 2 then 1 else 0 end) as ImportRows,
                               cast(isnull(sum(case when SourceTypeId = 1 then Amount else 0 end), 0) as decimal(18, 4)) as ManualAmountTotal,
                               cast(isnull(sum(case when SourceTypeId = 2 then Amount else 0 end), 0) as decimal(18, 4)) as ImportAmountTotal
                           from LedgerRows;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = BuildLedgerCommand(connection, sql, query);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return new AdjustmentLedgerSummaryRecord();
            }

            return new AdjustmentLedgerSummaryRecord
            {
                TotalRows = reader["TotalRows"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalRows"]),
                ManualRows = reader["ManualRows"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ManualRows"]),
                ImportRows = reader["ImportRows"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ImportRows"]),
                ManualAmountTotal = reader["ManualAmountTotal"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["ManualAmountTotal"]),
                ImportAmountTotal = reader["ImportAmountTotal"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["ImportAmountTotal"])
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Adjustment ledger summary failed for pay group {PayGroupId}, wage month {WageMonth}, wage year {WageYear}",
                query.PayGroupId,
                query.WageMonth,
                query.WageYear);
            throw new DataAccessException("Unable to load adjustment ledger summary.", ex);
        }
    }

    public async Task<PagedDataResult<AdjustmentEmployeeHistoryRowRecord>> QueryEmployeeHistoryAsync(
        AdjustmentEmployeeHistoryQueryRecord query,
        CancellationToken cancellationToken = default)
    {
        const string sql = LedgerMetadataSetupSql + """
                           with EmployeeHistory as
                           (
                               select
                                   SA.Id as AdjustmentId,
                                   SA.[Month] as WageMonth,
                                   SA.[Year] as WageYear,
                                   isnull(CM.ShortName, '') as ComponentCode,
                                   SA.ComponentDescription as ComponentName,
                                   cast(SA.Amount as decimal(18, 4)) as Amount,
                                   M.Remarks,
                                   isnull(M.SourceType, 1) as SourceTypeId,
                                   isnull(M.CreatedBy, 'legacy') as CreatedBy,
                                   cast(isnull(M.CreatedOn, cast(SA.PayDate as datetime2)) as datetime2) as CreatedOn
                               from dbo.SalaryAdjustment SA
                               inner join dbo.Employees E
                                   on E.EmpCode = SA.EmpCode
                               left join dbo.ComponentMaster CM
                                   on CM.Name = SA.ComponentDescription
                               left join dbo.AdjustmentLedgerMetadata M
                                   on M.AdjustmentId = SA.Id
                               where E.PayGroupId = @PayGroupId
                                 and SA.EmpCode = @EmployeeCode
                                 and (CM.ComponentTypeId = @ComponentTypeId or CM.ComponentTypeId is null)
                           )
                           select count(1) as TotalRows
                           from EmployeeHistory;

                           select
                               AdjustmentId,
                               WageMonth,
                               WageYear,
                               ComponentCode,
                               ComponentName,
                               Amount,
                               Remarks,
                               SourceTypeId,
                               CreatedBy,
                               CreatedOn
                           from EmployeeHistory
                           order by WageYear desc, WageMonth desc, CreatedOn desc, AdjustmentId desc
                           offset @Offset rows fetch next @PageSize rows only;
                           """;

        try
        {
            var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
            var pageSize = query.PageSize <= 0 ? 25 : query.PageSize;
            var offset = (pageNumber - 1) * pageSize;

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", query.PayGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", query.EmployeeCode.Trim());
            command.Parameters.AddWithValue("@ComponentTypeId", query.ComponentTypeId);
            command.Parameters.AddWithValue("@Offset", offset);
            command.Parameters.AddWithValue("@PageSize", pageSize);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            var totalRows = 0;
            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                totalRows = Convert.ToInt32(reader["TotalRows"]);
            }

            var rows = new List<AdjustmentEmployeeHistoryRowRecord>();
            await reader.NextResultAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new AdjustmentEmployeeHistoryRowRecord
                {
                    AdjustmentId = Convert.ToInt64(reader["AdjustmentId"]),
                    WageMonth = Convert.ToInt32(reader["WageMonth"]),
                    WageYear = Convert.ToInt32(reader["WageYear"]),
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentName = reader["ComponentName"]?.ToString()?.Trim() ?? string.Empty,
                    Amount = reader["Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Amount"]),
                    Remarks = reader["Remarks"]?.ToString(),
                    SourceTypeId = reader["SourceTypeId"] == DBNull.Value ? 1 : Convert.ToInt32(reader["SourceTypeId"]),
                    CreatedBy = reader["CreatedBy"]?.ToString()?.Trim() ?? "legacy",
                    CreatedOn = reader["CreatedOn"] == DBNull.Value ? DateTime.UtcNow : Convert.ToDateTime(reader["CreatedOn"])
                });
            }

            return new PagedDataResult<AdjustmentEmployeeHistoryRowRecord>
            {
                Rows = rows,
                TotalRows = totalRows
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Adjustment employee history query failed for pay group {PayGroupId}, employee {EmployeeCode}",
                query.PayGroupId,
                query.EmployeeCode);
            throw new DataAccessException("Unable to load employee adjustment history.", ex);
        }
    }

    private SqlCommand BuildLedgerCommand(SqlConnection connection, string sql, AdjustmentLedgerQueryRecord query)
    {
        var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
        var pageSize = query.PageSize <= 0 ? 50 : query.PageSize;
        var offset = (pageNumber - 1) * pageSize;

        var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PayGroupId", query.PayGroupId);
        command.Parameters.AddWithValue("@WageMonth", query.WageMonth);
        command.Parameters.AddWithValue("@WageYear", query.WageYear);
        command.Parameters.AddWithValue("@ComponentTypeId", query.ComponentTypeId);
        command.Parameters.AddWithValue("@EmployeeCode", string.IsNullOrWhiteSpace(query.EmployeeCode) ? DBNull.Value : query.EmployeeCode.Trim());
        command.Parameters.AddWithValue("@ComponentCode", string.IsNullOrWhiteSpace(query.ComponentCode) ? DBNull.Value : query.ComponentCode.Trim());
        command.Parameters.AddWithValue("@SourceTypeId", query.SourceTypeId.HasValue ? query.SourceTypeId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@Offset", offset);
        command.Parameters.AddWithValue("@PageSize", pageSize);
        return command;
    }

    private const string LedgerMetadataSetupSql = """
                                                  if object_id('dbo.AdjustmentLedgerMetadata', 'U') is null
                                                  begin
                                                      create table dbo.AdjustmentLedgerMetadata
                                                      (
                                                          AdjustmentId bigint not null primary key,
                                                          SourceType int not null,
                                                          CreatedBy nvarchar(100) not null,
                                                          CreatedOn datetime2 not null,
                                                          Remarks nvarchar(500) null,
                                                          ImportSessionId uniqueidentifier null,
                                                          OperationId uniqueidentifier null
                                                      );

                                                      create index IX_AdjustmentLedgerMetadata_SourceType
                                                          on dbo.AdjustmentLedgerMetadata(SourceType, CreatedOn desc);
                                                  end;
                                                  """;

    private const string LedgerRowsCteSql = """
                                            with LedgerRows as
                                            (
                                                select
                                                    SA.Id as AdjustmentId,
                                                    SA.EmpCode as EmployeeCode,
                                                    isnull(E.Name, '') as EmployeeName,
                                                    isnull(CM.ShortName, '') as ComponentCode,
                                                    SA.ComponentDescription as ComponentName,
                                                    cast(SA.Amount as decimal(18, 4)) as Amount,
                                                    M.Remarks,
                                                    isnull(M.SourceType, 1) as SourceTypeId,
                                                    isnull(M.CreatedBy, 'legacy') as CreatedBy,
                                                    cast(isnull(M.CreatedOn, cast(SA.PayDate as datetime2)) as datetime2) as CreatedOn,
                                                    cast(0 as bit) as HasConflict,
                                                    cast(null as nvarchar(500)) as ConflictReason
                                                from dbo.SalaryAdjustment SA
                                                inner join dbo.Employees E
                                                    on E.EmpCode = SA.EmpCode
                                                left join dbo.ComponentMaster CM
                                                    on CM.Name = SA.ComponentDescription
                                                left join dbo.AdjustmentLedgerMetadata M
                                                    on M.AdjustmentId = SA.Id
                                                where E.PayGroupId = @PayGroupId
                                                  and SA.[Month] = @WageMonth
                                                  and SA.[Year] = @WageYear
                                                  and (CM.ComponentTypeId = @ComponentTypeId or CM.ComponentTypeId is null)
                                                  and (@EmployeeCode is null or SA.EmpCode like @EmployeeCode + '%')
                                                  and (@ComponentCode is null or CM.ShortName = @ComponentCode)
                                                  and (@SourceTypeId is null or isnull(M.SourceType, 1) = @SourceTypeId)
                                            )
                                            """;
}
