using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Utilities;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class UtilitiesPaySheetReportRepository : IUtilitiesPaySheetReportRepository
{
    private readonly string _connectionString;
    private readonly ILogger<UtilitiesPaySheetReportRepository> _logger;

    public UtilitiesPaySheetReportRepository(
        IConfiguration configuration,
        ILogger<UtilitiesPaySheetReportRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<PaySheetReportDataRecord> ExecuteReportAsync(
        string storedProcedure,
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(storedProcedure))
        {
            throw new DataAccessException("Pay Sheet stored procedure is not configured.");
        }

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(storedProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 300
            };

            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Key, parameter.Value ?? DBNull.Value);
            }

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            await using (var setCommand = new SqlCommand("SET ARITHABORT ON;", connection))
            {
                await setCommand.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            var dataSet = new DataSet();
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(dataSet);

            return new PaySheetReportDataRecord
            {
                Tables = dataSet.Tables.Cast<DataTable>().Select(MapTable).ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to execute Pay Sheet report procedure {StoredProcedure}", storedProcedure);
            throw new DataAccessException("Unable to execute Pay Sheet report.", ex);
        }
    }

    public async Task<IReadOnlyList<PaySheetLocationRecord>> GetPtLocationsAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select cast(Id as nvarchar(50)) as Value,
                                  ltrim(rtrim(isnull(Name, cast(Id as nvarchar(50))))) as Label
                           from dbo.PTLocationMaster
                           order by Label;
                           """;

        try
        {
            var rows = new List<PaySheetLocationRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new PaySheetLocationRecord
                {
                    Value = reader["Value"]?.ToString()?.Trim() ?? string.Empty,
                    Label = reader["Label"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load PT locations for Pay Sheet.");
            throw new DataAccessException("Unable to load PT locations.", ex);
        }
    }

    private static PaySheetReportTableRecord MapTable(DataTable table)
    {
        var columns = table.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToList();
        var rows = table.Rows.Cast<DataRow>()
            .Select(row => columns.ToDictionary(
                column => column,
                column => FormatValue(row[column]),
                StringComparer.OrdinalIgnoreCase))
            .Cast<IReadOnlyDictionary<string, string>>()
            .ToList();

        return new PaySheetReportTableRecord
        {
            Name = string.IsNullOrWhiteSpace(table.TableName) ? "Sheet" : table.TableName,
            Columns = columns,
            Rows = rows
        };
    }

    private static string FormatValue(object? value)
    {
        return value switch
        {
            null or DBNull => string.Empty,
            DateTime date => date.ToString("dd-MM-yyyy"),
            decimal amount => amount.ToString("0.00"),
            double amount => amount.ToString("0.00"),
            float amount => amount.ToString("0.00"),
            _ => Convert.ToString(value)?.Replace(" 00:00:00", string.Empty).Trim() ?? string.Empty
        };
    }
}
