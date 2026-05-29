using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class TaxSheetHeaderSettingRepository : ITaxSheetHeaderSettingRepository
{
    private readonly string _connectionString;
    private readonly ILogger<TaxSheetHeaderSettingRepository> _logger;

    public TaxSheetHeaderSettingRepository(
        IConfiguration configuration,
        ILogger<TaxSheetHeaderSettingRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TaxSheetHeaderSettingRecord>> GetWorkspaceRowsAsync()
    {
        const string procedureName = "uspgetTaxPaySheetHeader";

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync().ConfigureAwait(false);
            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            var result = new List<TaxSheetHeaderSettingRecord>();
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                result.Add(new TaxSheetHeaderSettingRecord
                {
                    TaxColumnName = reader["ShortName"]?.ToString() ?? string.Empty,
                    ComponentType = reader["ComponentType"]?.ToString() ?? string.Empty,
                    SequenceOrder = reader["SequenceOrder"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["SequenceOrder"], CultureInfo.InvariantCulture),
                    TaxSheet = reader["Taxsheet"] != DBNull.Value && Convert.ToBoolean(reader["Taxsheet"], CultureInfo.InvariantCulture),
                    OneTimeTax = reader["OneTimeTax"] != DBNull.Value && Convert.ToBoolean(reader["OneTimeTax"], CultureInfo.InvariantCulture),
                    Arrear = reader["TaxArrear"] != DBNull.Value && Convert.ToBoolean(reader["TaxArrear"], CultureInfo.InvariantCulture)
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load tax-sheet header settings workspace rows.");
            throw new DataAccessException("Unable to load tax-sheet header settings.", ex);
        }
    }

    public async Task<string> GetWorkspaceVersionAsync()
    {
        const string sql = """
            SELECT
                ISNULL(TaxColumnName, '') AS TaxColumnName,
                ISNULL(ComponentType, '') AS ComponentType,
                ISNULL(SequenceOrder, 0) AS SequenceOrder,
                ISNULL(TaxSheet, 0) AS TaxSheet,
                ISNULL(OneTimeTax, 0) AS OneTimeTax,
                ISNULL(Arrear, 0) AS Arrear
            FROM dbo.TaxHeaderSettingMaster
            ORDER BY ComponentType, SequenceOrder, TaxColumnName
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync().ConfigureAwait(false);
            using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

            var payload = new StringBuilder();
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                payload
                    .Append(reader["TaxColumnName"]?.ToString() ?? string.Empty).Append('|')
                    .Append(reader["ComponentType"]?.ToString() ?? string.Empty).Append('|')
                    .Append(Convert.ToDecimal(reader["SequenceOrder"], CultureInfo.InvariantCulture).ToString("0.##", CultureInfo.InvariantCulture)).Append('|')
                    .Append(Convert.ToBoolean(reader["TaxSheet"], CultureInfo.InvariantCulture) ? '1' : '0').Append('|')
                    .Append(Convert.ToBoolean(reader["OneTimeTax"], CultureInfo.InvariantCulture) ? '1' : '0').Append('|')
                    .Append(Convert.ToBoolean(reader["Arrear"], CultureInfo.InvariantCulture) ? '1' : '0').Append(';');
            }

            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload.ToString()));
            return Convert.ToHexString(bytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to generate tax-sheet header settings workspace version.");
            throw new DataAccessException("Unable to generate the tax-sheet header settings version.", ex);
        }
    }

    public async Task ReplaceAsync(IReadOnlyList<TaxSheetHeaderSettingRecord> rows, string createdBy)
    {
        const string backupSql = "EXEC dbo.TaxHeaderSettingBackUp";
        const string deleteSql = "DELETE FROM dbo.TaxHeaderSettingMaster";
        const string syncSql = "EXEC dbo.SyncTaxComponentSequenceOrder";
        const string insertSql = """
            INSERT INTO dbo.TaxHeaderSettingMaster
            (
                TaxColumnName,
                ComponentType,
                SequenceOrder,
                TaxSheet,
                OneTimeTax,
                Arrear,
                CreatedBy,
                CreatedOn
            )
            VALUES
            (
                @TaxColumnName,
                @ComponentType,
                @SequenceOrder,
                @TaxSheet,
                @OneTimeTax,
                @Arrear,
                @CreatedBy,
                @CreatedOn
            )
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync().ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync().ConfigureAwait(false);

            try
            {
                using (var backupCommand = new SqlCommand(backupSql, connection, transaction))
                {
                    await backupCommand.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                using (var deleteCommand = new SqlCommand(deleteSql, connection, transaction))
                {
                    await deleteCommand.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                foreach (var row in rows)
                {
                    using var insertCommand = new SqlCommand(insertSql, connection, transaction);
                    insertCommand.Parameters.Add(new SqlParameter("@TaxColumnName", SqlDbType.NVarChar, 60) { Value = row.TaxColumnName });
                    insertCommand.Parameters.Add(new SqlParameter("@ComponentType", SqlDbType.Char, 1) { Value = row.ComponentType });
                    var sequence = new SqlParameter("@SequenceOrder", SqlDbType.Decimal)
                    {
                        Precision = 18,
                        Scale = 2,
                        Value = row.SequenceOrder
                    };
                    insertCommand.Parameters.Add(sequence);
                    insertCommand.Parameters.Add(new SqlParameter("@TaxSheet", SqlDbType.Bit) { Value = row.TaxSheet });
                    insertCommand.Parameters.Add(new SqlParameter("@OneTimeTax", SqlDbType.Bit) { Value = row.OneTimeTax });
                    insertCommand.Parameters.Add(new SqlParameter("@Arrear", SqlDbType.Bit) { Value = row.Arrear });
                    insertCommand.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 255) { Value = createdBy });
                    insertCommand.Parameters.Add(new SqlParameter("@CreatedOn", SqlDbType.DateTime) { Value = DateTime.Now });
                    await insertCommand.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                using (var syncCommand = new SqlCommand(syncSql, connection, transaction))
                {
                    await syncCommand.ExecuteNonQueryAsync().ConfigureAwait(false);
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
            _logger.LogError(ex, "Unable to replace tax-sheet header settings.");
            throw new DataAccessException("Unable to save tax-sheet header settings.", ex);
        }
    }
}
