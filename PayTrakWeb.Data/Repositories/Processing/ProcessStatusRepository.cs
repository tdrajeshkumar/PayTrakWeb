using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Data.Abstractions.Processing;
using PayTrakWeb.Data.Models.Processing;

namespace PayTrakWeb.Data.Repositories.Processing;

public sealed class ProcessStatusRepository : IProcessStatusRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ProcessStatusRepository> _logger;

    public ProcessStatusRepository(IConfiguration configuration, ILogger<ProcessStatusRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<ProcessStatusRecord?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           if object_id('dbo.ProcessStatus', 'U') is null
                           begin
                               select
                                   cast(0 as int) as TimeId,
                                   cast('Unavailable' as nvarchar(50)) as StatusState,
                                   cast('ProcessStatus table was not found.' as nvarchar(255)) as StatusMessage,
                                   cast(null as nvarchar(255)) as ProcessName,
                                   cast(null as datetime) as StartTime;
                               return;
                           end;

                           if col_length('dbo.ProcessStatus', 'StartTime') is not null
                           begin
                               select top (1)
                                   cast(TimeId as int) as TimeId,
                                   cast('ActivityObserved' as nvarchar(50)) as StatusState,
                                   cast('Latest ProcessStatus row observed.' as nvarchar(255)) as StatusMessage,
                                   cast(ProcessName as nvarchar(255)) as ProcessName,
                                   cast(StartTime as datetime) as StartTime
                               from dbo.ProcessStatus
                               order by TimeId desc;
                               return;
                           end;

                           if not exists(select 1 from dbo.ProcessStatus)
                           begin
                               select
                                   cast(0 as int) as TimeId,
                                   cast('NoRowsObserved' as nvarchar(50)) as StatusState,
                                   cast('ProcessStatus returned no rows.' as nvarchar(255)) as StatusMessage,
                                   cast(null as nvarchar(255)) as ProcessName,
                                   cast(null as datetime) as StartTime;
                               return;
                           end;

                           select top (1)
                               cast(TimeId as int) as TimeId,
                               cast('ActivityObserved' as nvarchar(50)) as StatusState,
                               cast('Latest ProcessStatus row observed.' as nvarchar(255)) as StatusMessage,
                               cast(ProcessName as nvarchar(255)) as ProcessName,
                               cast(null as datetime) as StartTime
                           from dbo.ProcessStatus
                           order by TimeId desc;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return new ProcessStatusRecord
                {
                    StatusState = "NoRowsObserved",
                    StatusMessage = "ProcessStatus returned no rows."
                };
            }

            return new ProcessStatusRecord
            {
                TimeId = reader["TimeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TimeId"]),
                ProcessName = reader["ProcessName"]?.ToString() ?? string.Empty,
                StartTime = reader["StartTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["StartTime"]),
                StatusState = reader["StatusState"]?.ToString() ?? "Unknown",
                StatusMessage = reader["StatusMessage"]?.ToString() ?? string.Empty
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Payroll process status lookup failed.");
            return new ProcessStatusRecord
            {
                StatusState = "LookupFailed",
                StatusMessage = "ProcessStatus lookup failed."
            };
        }
    }
}
