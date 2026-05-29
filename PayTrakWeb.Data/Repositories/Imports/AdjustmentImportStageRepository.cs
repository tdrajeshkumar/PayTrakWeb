using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class AdjustmentImportStageRepository : IAdjustmentImportStageRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AdjustmentImportStageRepository> _logger;

    public AdjustmentImportStageRepository(IConfiguration configuration, ILogger<AdjustmentImportStageRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task BulkInsertAsync(
        Guid sessionId,
        IReadOnlyCollection<AdjustmentImportStageRecord> rows,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await ClearAsync(sessionId, cancellationToken).ConfigureAwait(false);

            if (rows.Count == 0)
            {
                return;
            }

            var table = new DataTable();
            table.Columns.Add("SessionId", typeof(Guid));
            table.Columns.Add("RowNumber", typeof(int));
            table.Columns.Add("EmployeeCode", typeof(string));
            table.Columns.Add("EmployeeId", typeof(int));
            table.Columns.Add("ComponentCode", typeof(string));
            table.Columns.Add("ComponentId", typeof(int));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("IsValid", typeof(bool));
            table.Columns.Add("ValidationErrors", typeof(string));
            table.Columns.Add("CreatedOn", typeof(DateTime));

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                dataRow["SessionId"] = row.SessionId;
                dataRow["RowNumber"] = row.RowNumber;
                dataRow["EmployeeCode"] = row.EmployeeCode;
                dataRow["EmployeeId"] = (object?)row.EmployeeId ?? DBNull.Value;
                dataRow["ComponentCode"] = row.ComponentCode;
                dataRow["ComponentId"] = (object?)row.ComponentId ?? DBNull.Value;
                dataRow["Amount"] = (object?)row.Amount ?? DBNull.Value;
                dataRow["Remarks"] = (object?)row.Remarks ?? DBNull.Value;
                dataRow["IsValid"] = row.IsValid;
                dataRow["ValidationErrors"] = (object?)row.ValidationErrors ?? DBNull.Value;
                dataRow["CreatedOn"] = row.CreatedOn;
                table.Rows.Add(dataRow);
            }

            using var bulkCopy = new SqlBulkCopy(_connectionString, SqlBulkCopyOptions.Default);
            bulkCopy.DestinationTableName = "dbo.AdjustmentImportStage";
            bulkCopy.ColumnMappings.Add("SessionId", "SessionId");
            bulkCopy.ColumnMappings.Add("RowNumber", "RowNumber");
            bulkCopy.ColumnMappings.Add("EmployeeCode", "EmployeeCode");
            bulkCopy.ColumnMappings.Add("EmployeeId", "EmployeeId");
            bulkCopy.ColumnMappings.Add("ComponentCode", "ComponentCode");
            bulkCopy.ColumnMappings.Add("ComponentId", "ComponentId");
            bulkCopy.ColumnMappings.Add("Amount", "Amount");
            bulkCopy.ColumnMappings.Add("Remarks", "Remarks");
            bulkCopy.ColumnMappings.Add("IsValid", "IsValid");
            bulkCopy.ColumnMappings.Add("ValidationErrors", "ValidationErrors");
            bulkCopy.ColumnMappings.Add("CreatedOn", "CreatedOn");
            await bulkCopy.WriteToServerAsync(table, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment import staging bulk insert failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to stage adjustment import rows.", ex);
        }
    }

    public async Task<IReadOnlyList<AdjustmentImportStageRecord>> GetBySessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select StageRowId, SessionId, RowNumber, EmployeeCode, EmployeeId,
                                  ComponentCode, ComponentId, Amount, Remarks, IsValid, ValidationErrors, CreatedOn
                           from dbo.AdjustmentImportStage
                           where SessionId = @SessionId
                           order by RowNumber, StageRowId;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var result = new List<AdjustmentImportStageRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new AdjustmentImportStageRecord
                {
                    StageRowId = Convert.ToInt64(reader["StageRowId"]),
                    SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                    RowNumber = Convert.ToInt32(reader["RowNumber"]),
                    EmployeeCode = reader["EmployeeCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeId = reader["EmployeeId"] == DBNull.Value ? null : Convert.ToInt32(reader["EmployeeId"]),
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentId = reader["ComponentId"] == DBNull.Value ? null : Convert.ToInt32(reader["ComponentId"]),
                    Amount = reader["Amount"] == DBNull.Value ? null : Convert.ToDecimal(reader["Amount"]),
                    Remarks = reader["Remarks"]?.ToString(),
                    IsValid = reader["IsValid"] != DBNull.Value && Convert.ToBoolean(reader["IsValid"]),
                    ValidationErrors = reader["ValidationErrors"]?.ToString(),
                    CreatedOn = Convert.ToDateTime(reader["CreatedOn"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment import staging lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load staged adjustment import rows.", ex);
        }
    }

    public async Task<(IReadOnlyList<AdjustmentImportStageRecord> Rows, int TotalRows)> GetPagedAsync(
        Guid sessionId,
        int pageNumber,
        int pageSize,
        bool? isValid,
        bool? conflictRowsOnly,
        string? employeeCode,
        string? componentCode,
        string? validationErrorContains,
        string? sortBy,
        bool sortDescending,
        CancellationToken cancellationToken = default)
    {
        await EnsureTableAsync(cancellationToken).ConfigureAwait(false);

        var offset = Math.Max(pageNumber - 1, 0) * Math.Max(pageSize, 1);
        var effectivePageSize = Math.Max(pageSize, 1);
        var sortColumn = ResolveSortColumn(sortBy);
        var sortDirection = sortDescending ? "desc" : "asc";

        var filters = new List<string>
        {
            "SessionId = @SessionId"
        };

        if (isValid.HasValue)
        {
            filters.Add("IsValid = @IsValid");
        }

        if (conflictRowsOnly == true)
        {
            filters.Add("(isnull(ValidationErrors, '') like '%conflict%' or isnull(ValidationErrors, '') like '%already committed%')");
        }

        if (!string.IsNullOrWhiteSpace(employeeCode))
        {
            filters.Add("EmployeeCode like @EmployeeCode");
        }

        if (!string.IsNullOrWhiteSpace(componentCode))
        {
            filters.Add("ComponentCode like @ComponentCode");
        }

        if (!string.IsNullOrWhiteSpace(validationErrorContains))
        {
            filters.Add("ValidationErrors like @ValidationErrorContains");
        }

        var whereClause = string.Join(" and ", filters);
        var sql = $"""
                   select count(1)
                   from dbo.AdjustmentImportStage AIS
                   left join dbo.Employees E
                       on E.EmpCode = AIS.EmployeeCode
                   where {whereClause};

                   select AIS.StageRowId, AIS.SessionId, AIS.RowNumber, AIS.EmployeeCode, AIS.EmployeeId,
                          E.Name as EmployeeName,
                          AIS.ComponentCode, AIS.ComponentId, AIS.Amount, AIS.Remarks, AIS.IsValid, AIS.ValidationErrors, AIS.CreatedOn
                   from dbo.AdjustmentImportStage AIS
                   left join dbo.Employees E
                       on E.EmpCode = AIS.EmployeeCode
                   where {whereClause}
                   order by {sortColumn} {sortDirection}, StageRowId asc
                   offset @Offset rows fetch next @PageSize rows only;
                   """;

        try
        {
            var rows = new List<AdjustmentImportStageRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@SessionId", sessionId);
            command.Parameters.AddWithValue("@Offset", offset);
            command.Parameters.AddWithValue("@PageSize", effectivePageSize);

            if (isValid.HasValue)
            {
                command.Parameters.AddWithValue("@IsValid", isValid.Value);
            }

            if (!string.IsNullOrWhiteSpace(employeeCode))
            {
                command.Parameters.AddWithValue("@EmployeeCode", $"{employeeCode.Trim()}%");
            }

            if (!string.IsNullOrWhiteSpace(componentCode))
            {
                command.Parameters.AddWithValue("@ComponentCode", $"{componentCode.Trim()}%");
            }

            if (!string.IsNullOrWhiteSpace(validationErrorContains))
            {
                command.Parameters.AddWithValue("@ValidationErrorContains", $"%{validationErrorContains.Trim()}%");
            }

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            var totalRows = 0;
            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                totalRows = Convert.ToInt32(reader[0]);
            }

            await reader.NextResultAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new AdjustmentImportStageRecord
                {
                    StageRowId = Convert.ToInt64(reader["StageRowId"]),
                    SessionId = reader.GetGuid(reader.GetOrdinal("SessionId")),
                    RowNumber = Convert.ToInt32(reader["RowNumber"]),
                    EmployeeCode = reader["EmployeeCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeId = reader["EmployeeId"] == DBNull.Value ? null : Convert.ToInt32(reader["EmployeeId"]),
                    EmployeeName = reader["EmployeeName"]?.ToString(),
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentId = reader["ComponentId"] == DBNull.Value ? null : Convert.ToInt32(reader["ComponentId"]),
                    Amount = reader["Amount"] == DBNull.Value ? null : Convert.ToDecimal(reader["Amount"]),
                    Remarks = reader["Remarks"]?.ToString(),
                    IsValid = reader["IsValid"] != DBNull.Value && Convert.ToBoolean(reader["IsValid"]),
                    ValidationErrors = reader["ValidationErrors"]?.ToString(),
                    CreatedOn = Convert.ToDateTime(reader["CreatedOn"])
                });
            }

            return (rows, totalRows);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment import paged review lookup failed for session {SessionId}", sessionId);
            throw new DataAccessException("Unable to load paged adjustment import review rows.", ex);
        }
    }

    public async Task ClearAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           delete from dbo.AdjustmentImportStage
                           where SessionId = @SessionId;
                           """;

        await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SessionId", sessionId);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.AdjustmentImportStage', 'U') is null
                           begin
                               create table dbo.AdjustmentImportStage
                               (
                                   StageRowId bigint identity(1,1) primary key,
                                   SessionId uniqueidentifier not null,
                                   RowNumber int not null,
                                   EmployeeCode nvarchar(50) not null,
                                   EmployeeId int null,
                                   ComponentCode nvarchar(50) not null,
                                   ComponentId int null,
                                   Amount decimal(18,4) null,
                                   Remarks nvarchar(500) null,
                                   IsValid bit not null,
                                   ValidationErrors nvarchar(max) null,
                                   CreatedOn datetime2 not null
                               );
                           end;

                           if not exists (
                               select 1
                               from sys.indexes
                               where name = 'IX_AdjustmentImportStage_SessionId'
                                 and object_id = object_id('dbo.AdjustmentImportStage')
                           )
                           begin
                               create index IX_AdjustmentImportStage_SessionId
                               on dbo.AdjustmentImportStage(SessionId);
                           end;

                           if not exists (
                               select 1
                               from sys.indexes
                               where name = 'IX_AdjustmentImportStage_SessionId_IsValid'
                                 and object_id = object_id('dbo.AdjustmentImportStage')
                           )
                           begin
                               create index IX_AdjustmentImportStage_SessionId_IsValid
                               on dbo.AdjustmentImportStage(SessionId, IsValid);
                           end;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static string ResolveSortColumn(string? sortBy)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "employeecode" => "AIS.EmployeeCode",
            "employeename" => "E.Name",
            "componentcode" => "AIS.ComponentCode",
            "amount" => "AIS.Amount",
            "isvalid" => "AIS.IsValid",
            _ => "AIS.RowNumber"
        };
    }
}
