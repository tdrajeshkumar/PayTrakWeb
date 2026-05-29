using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class PaySheetHeaderSettingRepository : IPaySheetHeaderSettingRepository
{
    private readonly string _connectionString;
    private readonly ILogger<PaySheetHeaderSettingRepository> _logger;

    public PaySheetHeaderSettingRepository(
        IConfiguration configuration,
        ILogger<PaySheetHeaderSettingRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<PaySheetHeaderColumnRecord>> GetAvailableColumnsAsync()
    {
        const string sql = """
            SELECT
                ID,
                ISNULL(ActualColumn, '') AS ActualColumn,
                ISNULL(DisplayColumn, '') AS DisplayColumn
            FROM dbo.MappingColumn
            WHERE TableName = 'PaySheet'
            ORDER BY ID
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync().ConfigureAwait(false);
            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            var result = new List<PaySheetHeaderColumnRecord>();
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                result.Add(new PaySheetHeaderColumnRecord
                {
                    Id = reader.GetInt32(reader.GetOrdinal("ID")),
                    ActualColumn = reader["ActualColumn"]?.ToString() ?? string.Empty,
                    DisplayColumn = reader["DisplayColumn"]?.ToString() ?? string.Empty
                });
            }

            if (result.Count > 0)
            {
                return result;
            }

            return await LoadFallbackColumnsFromCurrentSettingsAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load pay-sheet header mapping columns.");
            throw;
        }
    }

    public async Task<IReadOnlyList<PaySheetHeaderSettingRecord>> GetCurrentSettingsAsync(int payGroupId)
    {
        const string sql = """
            SELECT
                PayGroupId,
                ISNULL(ColumnName, '') AS ColumnName,
                ISNULL(DisPlayColumn, '') AS DisPlayColumn,
                SequenceNo,
                ISNULL(IsRequired, 0) AS IsRequired
            FROM dbo.PaySheetHeaderSettingMaster
            WHERE PayGroupId = @PayGroupId
            ORDER BY SequenceNo, Id
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add(new SqlParameter("@PayGroupId", SqlDbType.Int) { Value = payGroupId });
            await connection.OpenAsync().ConfigureAwait(false);
            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            var result = new List<PaySheetHeaderSettingRecord>();
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                result.Add(new PaySheetHeaderSettingRecord
                {
                    PayGroupId = reader.GetInt32(reader.GetOrdinal("PayGroupId")),
                    ColumnName = reader["ColumnName"]?.ToString() ?? string.Empty,
                    DisplayColumn = reader["DisPlayColumn"]?.ToString() ?? string.Empty,
                    SequenceNo = Convert.ToInt32(reader["SequenceNo"]),
                    IsRequired = reader["IsRequired"] != DBNull.Value && Convert.ToBoolean(reader["IsRequired"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load pay-sheet header settings for pay group {PayGroupId}", payGroupId);
            throw;
        }
    }

    public async Task ReplaceAsync(int payGroupId, IReadOnlyList<PaySheetHeaderSettingRecord> settings, string createdBy)
    {
        const string deleteSql = """
            DELETE FROM dbo.PaySheetHeaderSettingMaster
            WHERE PayGroupId = @PayGroupId
            """;

                const string insertSql = """
            INSERT INTO dbo.PaySheetHeaderSettingMaster
            (
                PayGroupId,
                ColumnName,
                DisPlayColumn,
                SequenceNo,
                IsRequired,
                CreatedBy,
                CreatedOn
            )
            VALUES
            (
                @PayGroupId,
                @ColumnName,
                @DisPlayColumn,
                @SequenceNo,
                @IsRequired,
                @CreatedBy,
                @CreatedOn
            )
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync().ConfigureAwait(false);
            using var transaction = await connection.BeginTransactionAsync().ConfigureAwait(false);

            try
            {
                using (var deleteCommand = new SqlCommand(deleteSql, connection, (SqlTransaction)transaction))
                {
                    deleteCommand.Parameters.Add(new SqlParameter("@PayGroupId", SqlDbType.Int) { Value = payGroupId });
                    await deleteCommand.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                foreach (var setting in settings)
                {
                    using var insertCommand = new SqlCommand(insertSql, connection, (SqlTransaction)transaction);
                    insertCommand.Parameters.Add(new SqlParameter("@PayGroupId", SqlDbType.Int) { Value = payGroupId });
                    insertCommand.Parameters.Add(new SqlParameter("@ColumnName", SqlDbType.NVarChar, 60) { Value = setting.ColumnName });
                    insertCommand.Parameters.Add(new SqlParameter("@DisPlayColumn", SqlDbType.NVarChar, 60) { Value = string.IsNullOrWhiteSpace(setting.DisplayColumn) ? setting.ColumnName : setting.DisplayColumn });
                    insertCommand.Parameters.Add(new SqlParameter("@SequenceNo", SqlDbType.Int) { Value = setting.SequenceNo });
                    insertCommand.Parameters.Add(new SqlParameter("@IsRequired", SqlDbType.Bit) { Value = setting.IsRequired });
                    insertCommand.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 20) { Value = createdBy });
                    insertCommand.Parameters.Add(new SqlParameter("@CreatedOn", SqlDbType.DateTime) { Value = DateTime.Now });
                    await insertCommand.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                await transaction.CommitAsync().ConfigureAwait(false);
            }
            catch
            {
                await transaction.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to replace pay-sheet header settings for pay group {PayGroupId}", payGroupId);
            throw;
        }
    }

    private async Task<IReadOnlyList<PaySheetHeaderColumnRecord>> LoadFallbackColumnsFromCurrentSettingsAsync()
    {
        const string sql = """
            WITH DistinctHeaders AS
            (
                SELECT
                    ISNULL(ColumnName, '') AS ActualColumn,
                    ISNULL(DisPlayColumn, ISNULL(ColumnName, '')) AS DisplayColumn,
                    MIN(SequenceNo) AS FirstSequenceNo
                FROM dbo.PaySheetHeaderSettingMaster
                GROUP BY
                    ISNULL(ColumnName, ''),
                    ISNULL(DisPlayColumn, ISNULL(ColumnName, ''))
            )
            SELECT
                ROW_NUMBER() OVER (ORDER BY FirstSequenceNo, ActualColumn) AS ID,
                ActualColumn,
                DisplayColumn
            FROM DistinctHeaders
            ORDER BY FirstSequenceNo, ActualColumn
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync().ConfigureAwait(false);
        using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

        var result = new List<PaySheetHeaderColumnRecord>();
        while (await reader.ReadAsync().ConfigureAwait(false))
        {
            result.Add(new PaySheetHeaderColumnRecord
            {
                Id = Convert.ToInt32(reader["ID"]),
                ActualColumn = reader["ActualColumn"]?.ToString() ?? string.Empty,
                DisplayColumn = reader["DisplayColumn"]?.ToString() ?? string.Empty
            });
        }

        return result;
    }
}
