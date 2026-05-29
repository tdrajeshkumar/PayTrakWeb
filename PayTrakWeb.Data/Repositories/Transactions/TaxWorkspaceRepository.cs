using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Repositories.Transactions;

public sealed class TaxWorkspaceRepository : ITaxWorkspaceRepository
{
    private static readonly Regex SafeIdentifierPattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly string _connectionString;
    private readonly ILogger<TaxWorkspaceRepository> _logger;

    public TaxWorkspaceRepository(IConfiguration configuration, ILogger<TaxWorkspaceRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TaxEntryComponentRecord>> GetTaxEntryComponentsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select TCM.ShortName,
                                  TCM.Name,
                                  cast(coalesce(nullif(TCM.SeqOrder, 0), TCM.Id) as int) as DisplayOrder
                           from dbo.TaxComponentMaster TCM
                           inner join sys.columns C
                               on C.object_id = object_id(N'dbo.TaxDeclProof')
                              and C.name = TCM.ShortName
                           where isnull(TCM.EntryType, 'N') = 'Y'
                           order by cast(coalesce(nullif(TCM.SeqOrder, 0), TCM.Id) as int), TCM.Name;
                           """;

        try
        {
            var rows = new List<TaxEntryComponentRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new TaxEntryComponentRecord
                {
                    ColumnKey = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                    HeaderText = reader["Name"]?.ToString()?.Trim() ?? string.Empty,
                    DisplayOrder = reader["DisplayOrder"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DisplayOrder"])
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax entry component lookup failed.");
            throw new DataAccessException("Unable to load tax entry component metadata.", ex);
        }
    }

    public async Task<IReadOnlyList<TransactionComponentRecord>> GetTaxAdjustmentComponentsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select TCM.ShortName,
                                  TCM.Name,
                                  cast(coalesce(nullif(TCM.SeqOrder, 0), TCM.Id) as int) as DisplayOrder
                           from dbo.TaxComponentMaster TCM
                           inner join sys.columns C
                               on C.object_id = object_id(N'dbo.TaxAdjustmentsDecl')
                              and C.name = TCM.ShortName
                           where isnull(TCM.TaxAdjustmentChk, 0) = 1
                           order by cast(coalesce(nullif(TCM.SeqOrder, 0), TCM.Id) as int), TCM.Name;
                           """;

        try
        {
            var rows = new List<TransactionComponentRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new TransactionComponentRecord
                {
                    ColumnKey = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                    HeaderText = reader["Name"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentCode = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentTypeId = 0,
                    DisplayOrder = reader["DisplayOrder"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DisplayOrder"]),
                    DataTypeId = 1
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax adjustment component lookup failed.");
            throw new DataAccessException("Unable to load tax adjustment component metadata.", ex);
        }
    }

    public async Task<IReadOnlyList<TdsLocationRecord>> GetTdsLocationsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id, Name, ShortName
                           from dbo.TDSLocationMaster
                           order by Name;
                           """;

        try
        {
            var rows = new List<TdsLocationRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new TdsLocationRecord
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"]?.ToString()?.Trim() ?? string.Empty,
                    ShortName = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TDS location lookup failed.");
            throw new DataAccessException("Unable to load TDS locations.", ex);
        }
    }

    public async Task<TaxEntryWorkspaceRecord> GetTaxEntryAsync(
        int payGroupId,
        string employeeCode,
        DateTime financialYearFrom,
        DateTime financialYearTo,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select *
                           from dbo.TaxDeclProof
                           where PayGroupId = @PayGroupId
                             and EmpCode = @EmployeeCode
                             and FYDateFrom = @FYDateFrom
                             and FYDateTo = @FYDateTo
                             and Decl_Proof in ('D', 'P')
                           order by Decl_Proof;
                           """;

        var components = await GetTaxEntryComponentsAsync(cancellationToken).ConfigureAwait(false);
        var declared = components.ToDictionary(item => item.ColumnKey, _ => 0m, StringComparer.OrdinalIgnoreCase);
        var proof = components.ToDictionary(item => item.ColumnKey, _ => 0m, StringComparer.OrdinalIgnoreCase);
        var tdsLocation = string.Empty;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode.Trim());
            command.Parameters.AddWithValue("@FYDateFrom", financialYearFrom.Date);
            command.Parameters.AddWithValue("@FYDateTo", financialYearTo.Date);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var target = string.Equals(reader["Decl_Proof"]?.ToString(), "P", StringComparison.OrdinalIgnoreCase)
                    ? proof
                    : declared;

                foreach (var component in components)
                {
                    target[component.ColumnKey] = ReadDecimal(reader, component.ColumnKey);
                }

                if (string.IsNullOrWhiteSpace(tdsLocation))
                {
                    tdsLocation = reader["TDS_LOCATION"]?.ToString()?.Trim() ?? string.Empty;
                }
            }

            return new TaxEntryWorkspaceRecord
            {
                EmployeeCode = employeeCode.Trim(),
                PayGroupId = payGroupId,
                FinancialYearFrom = financialYearFrom.Date,
                FinancialYearTo = financialYearTo.Date,
                TdsLocation = tdsLocation,
                DeclaredValues = declared,
                ProofValues = proof
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax entry lookup failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to load tax entry.", ex);
        }
    }

    public async Task SaveTaxEntryAsync(TaxEntryWorkspaceRecord record, CancellationToken cancellationToken = default)
    {
        var components = await GetTaxEntryComponentsAsync(cancellationToken).ConfigureAwait(false);
        var columnKeys = components.Select(item => item.ColumnKey).ToList();
        var tdsLocation = string.IsNullOrWhiteSpace(record.TdsLocation)
            ? await GetDefaultTdsLocationNameAsync(cancellationToken).ConfigureAwait(false)
            : record.TdsLocation.Trim();

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                await UpsertTaxEntryRowAsync(connection, transaction, record, columnKeys, record.DeclaredValues, "D", tdsLocation, cancellationToken).ConfigureAwait(false);
                await UpsertTaxEntryRowAsync(connection, transaction, record, columnKeys, record.ProofValues, "P", tdsLocation, cancellationToken).ConfigureAwait(false);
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
            _logger.LogError(ex, "Tax entry save failed for {EmployeeCode}", record.EmployeeCode);
            throw new DataAccessException("Unable to save tax entry.", ex);
        }
    }

    public async Task<IReadOnlyList<TransactionGridRecord>> GetTaxAdjustmentRowsAsync(
        int payGroupId,
        DateTime financialYearFrom,
        DateTime financialYearTo,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        var components = await GetTaxAdjustmentComponentsAsync(cancellationToken).ConfigureAwait(false);
        var selectColumns = string.Join(", ", components.Select(component =>
        {
            var safeColumn = QuoteIdentifier(component.ColumnKey);
            return $"coalesce(TA.{safeColumn}, cast(0.00 as decimal(18, 2))) as {safeColumn}";
        }));

        var filterByEmployee = employeeCodes.Count > 0;
        var sql = $"""
                   select
                       E.EmpCode,
                       ltrim(rtrim(concat(isnull(E.Name, ''), ' ', isnull(E.MiddleName, ''), ' ', isnull(E.LastName, '')))) as Name
                       {(selectColumns.Length > 0 ? ", " + selectColumns : string.Empty)}
                   from dbo.Employees E
                   left join dbo.TaxAdjustmentsDecl TA
                       on TA.EmpCode = E.EmpCode
                      and TA.PayGroupId = E.PayGroupId
                      and TA.FYDateFrom = @FYDateFrom
                      and TA.FYDateTo = @FYDateTo
                   where E.PayGroupId = @PayGroupId
                     and isnull(E.ActiveStatusId, 0) <> 2
                     {(filterByEmployee ? "and E.EmpCode in (select value from string_split(@EmployeeCodes, ','))" : string.Empty)}
                   order by E.EmpCode;
                   """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@FYDateFrom", financialYearFrom.Date);
            command.Parameters.AddWithValue("@FYDateTo", financialYearTo.Date);
            if (filterByEmployee)
            {
                command.Parameters.AddWithValue("@EmployeeCodes", string.Join(",", employeeCodes));
            }

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return await LoadRecordsAsync(command, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax adjustment retrieval failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load tax adjustment rows.", ex);
        }
    }

    public async Task<int> SaveTaxAdjustmentRowsAsync(
        IReadOnlyCollection<TransactionPersistenceRow> rows,
        Guid operationId,
        CancellationToken cancellationToken = default)
    {
        if (rows.Count == 0)
        {
            return 0;
        }

        try
        {
            var defaultTdsLocationId = await GetDefaultTdsLocationIdAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                var savedRows = 0;
                foreach (var row in rows)
                {
                    if (row.Cells.Count == 0)
                    {
                        continue;
                    }

                    if (await TaxAdjustmentRowExistsAsync(connection, transaction, row, cancellationToken).ConfigureAwait(false))
                    {
                        await UpdateTaxAdjustmentRowAsync(connection, transaction, row, defaultTdsLocationId, cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        await InsertTaxAdjustmentRowAsync(connection, transaction, row, defaultTdsLocationId, cancellationToken).ConfigureAwait(false);
                    }

                    savedRows++;
                }

                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Tax adjustment save completed OperationId={OperationId} SavedRows={SavedRows}", operationId, savedRows);
                return savedRows;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tax adjustment save failed OperationId={OperationId}", operationId);
            throw new DataAccessException("Unable to save tax adjustment rows.", ex);
        }
    }

    private static async Task<List<TransactionGridRecord>> LoadRecordsAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        var records = new List<TransactionGridRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < reader.FieldCount; index++)
            {
                values[reader.GetName(index)] = reader.IsDBNull(index) ? null : reader.GetValue(index);
            }

            records.Add(new TransactionGridRecord
            {
                Values = values
            });
        }

        return records;
    }

    private async Task UpsertTaxEntryRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        TaxEntryWorkspaceRecord record,
        IReadOnlyList<string> columnKeys,
        IReadOnlyDictionary<string, decimal> values,
        string declarationProof,
        string tdsLocation,
        CancellationToken cancellationToken)
    {
        var existsSql = """
                        select count(1)
                        from dbo.TaxDeclProof
                        where EmpCode = @EmpCode
                          and PayGroupId = @PayGroupId
                          and FYDateFrom = @FYDateFrom
                          and FYDateTo = @FYDateTo
                          and Decl_Proof = @DeclProof;
                        """;

        await using var existsCommand = new SqlCommand(existsSql, connection, transaction);
        existsCommand.Parameters.AddWithValue("@EmpCode", record.EmployeeCode);
        existsCommand.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
        existsCommand.Parameters.AddWithValue("@FYDateFrom", record.FinancialYearFrom.Date);
        existsCommand.Parameters.AddWithValue("@FYDateTo", record.FinancialYearTo.Date);
        existsCommand.Parameters.AddWithValue("@DeclProof", declarationProof);
        var exists = Convert.ToInt32(await existsCommand.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0) > 0;

        var assignments = new List<string>
        {
            "[TDS_LOCATION] = @TdsLocation",
            "[ImportDate] = coalesce([ImportDate], @ImportDate)",
            "[ImportFileName] = coalesce([ImportFileName], @ImportFileName)",
            "[IsUpdatedToTaxRegister] = coalesce([IsUpdatedToTaxRegister], 0)",
            "[IsClosed] = coalesce([IsClosed], 0)",
            "[Is_Processed] = coalesce([Is_Processed], 0)"
        };

        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };
        command.Parameters.AddWithValue("@EmpCode", record.EmployeeCode);
        command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
        command.Parameters.AddWithValue("@FYDateFrom", record.FinancialYearFrom.Date);
        command.Parameters.AddWithValue("@FYDateTo", record.FinancialYearTo.Date);
        command.Parameters.AddWithValue("@DeclProof", declarationProof);
        command.Parameters.AddWithValue("@TdsLocation", tdsLocation);
        command.Parameters.AddWithValue("@ImportDate", DateTime.UtcNow);
        command.Parameters.AddWithValue("@ImportFileName", "Web Tax Entry");

        var columns = new List<string>
        {
            "[EmpCode]",
            "[PayGroupId]",
            "[FYDateFrom]",
            "[FYDateTo]",
            "[WagePeriodFrom]",
            "[WagePeriodTo]",
            "[TDS_LOCATION]",
            "[ImportDate]",
            "[IsUpdatedToTaxRegister]",
            "[ImportFileName]",
            "[Decl_Proof]",
            "[IsClosed]",
            "[Is_Processed]"
        };
        var insertValues = new List<string>
        {
            "@EmpCode",
            "@PayGroupId",
            "@FYDateFrom",
            "@FYDateTo",
            "@WagePeriodFrom",
            "@WagePeriodTo",
            "@TdsLocation",
            "@ImportDate",
            "0",
            "@ImportFileName",
            "@DeclProof",
            "0",
            "0"
        };

        command.Parameters.AddWithValue("@WagePeriodFrom", record.FinancialYearFrom.Date);
        command.Parameters.AddWithValue("@WagePeriodTo", record.FinancialYearTo.Date);

        for (var index = 0; index < columnKeys.Count; index++)
        {
            var columnKey = columnKeys[index];
            var safeColumn = QuoteIdentifier(columnKey);
            var parameterName = $"@Value{index}";
            assignments.Add($"{safeColumn} = {parameterName}");
            columns.Add(safeColumn);
            insertValues.Add(parameterName);
            var value = values.TryGetValue(columnKey, out var amount) ? amount : 0m;
            command.Parameters.AddWithValue(parameterName, value);
        }

        command.CommandText = exists
            ? $"""
               update dbo.TaxDeclProof
               set {string.Join(", ", assignments)}
               where EmpCode = @EmpCode
                 and PayGroupId = @PayGroupId
                 and FYDateFrom = @FYDateFrom
                 and FYDateTo = @FYDateTo
                 and Decl_Proof = @DeclProof;
               """
            : $"""
               insert into dbo.TaxDeclProof ({string.Join(", ", columns)})
               values ({string.Join(", ", insertValues)});
               """;

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<bool> TaxAdjustmentRowExistsAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        TransactionPersistenceRow row,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           select count(1)
                           from dbo.TaxAdjustmentsDecl
                           where EmpCode = @EmpCode
                             and PayGroupId = @PayGroupId
                             and FYDateFrom = @FYDateFrom
                             and FYDateTo = @FYDateTo;
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        AddTaxAdjustmentKeyParameters(command, row);
        var count = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0);
        return count > 0;
    }

    private static async Task UpdateTaxAdjustmentRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        TransactionPersistenceRow row,
        int defaultTdsLocationId,
        CancellationToken cancellationToken)
    {
        var assignments = new List<string>
        {
            "[TDSLOCATIONId] = coalesce([TDSLOCATIONId], @DefaultTdsLocationId)",
            "[IsProcessed] = coalesce([IsProcessed], 0)"
        };

        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };
        AddTaxAdjustmentKeyParameters(command, row);
        command.Parameters.AddWithValue("@DefaultTdsLocationId", defaultTdsLocationId);

        for (var index = 0; index < row.Cells.Count; index++)
        {
            var cell = row.Cells[index];
            var parameterName = $"@Value{index}";
            assignments.Add($"{QuoteIdentifier(cell.ColumnKey)} = {parameterName}");
            command.Parameters.AddWithValue(parameterName, cell.CurrentValue ?? DBNull.Value);
        }

        command.CommandText = $"""
                               update dbo.TaxAdjustmentsDecl
                               set {string.Join(", ", assignments)}
                               where EmpCode = @EmpCode
                                 and PayGroupId = @PayGroupId
                                 and FYDateFrom = @FYDateFrom
                                 and FYDateTo = @FYDateTo;
                               """;

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task InsertTaxAdjustmentRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        TransactionPersistenceRow row,
        int defaultTdsLocationId,
        CancellationToken cancellationToken)
    {
        var columns = new List<string>
        {
            "[EmpCode]",
            "[PayGroupId]",
            "[FYDateFrom]",
            "[FYDateTo]",
            "[ImportDate]",
            "[ImportFileName]",
            "[TDSLOCATIONId]",
            "[IsProcessed]"
        };
        var values = new List<string>
        {
            "@EmpCode",
            "@PayGroupId",
            "@FYDateFrom",
            "@FYDateTo",
            "@ImportDate",
            "@ImportFileName",
            "@DefaultTdsLocationId",
            "0"
        };

        await using var command = new SqlCommand { Connection = connection, Transaction = transaction };
        AddTaxAdjustmentKeyParameters(command, row);
        command.Parameters.AddWithValue("@ImportDate", DateTime.UtcNow);
        command.Parameters.AddWithValue("@ImportFileName", "Web Tax Adjustment");
        command.Parameters.AddWithValue("@DefaultTdsLocationId", defaultTdsLocationId);

        for (var index = 0; index < row.Cells.Count; index++)
        {
            var cell = row.Cells[index];
            var parameterName = $"@Value{index}";
            columns.Add(QuoteIdentifier(cell.ColumnKey));
            values.Add(parameterName);
            command.Parameters.AddWithValue(parameterName, cell.CurrentValue ?? DBNull.Value);
        }

        command.CommandText = $"""
                               insert into dbo.TaxAdjustmentsDecl ({string.Join(", ", columns)})
                               values ({string.Join(", ", values)});
                               """;

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void AddTaxAdjustmentKeyParameters(SqlCommand command, TransactionPersistenceRow row)
    {
        command.Parameters.AddWithValue("@EmpCode", row.EmployeeCode);
        command.Parameters.AddWithValue("@PayGroupId", row.PayGroupId);
        command.Parameters.AddWithValue("@FYDateFrom", row.WageDateFrom.Date);
        command.Parameters.AddWithValue("@FYDateTo", row.WageDateTo.Date);
    }

    private async Task<int> GetDefaultTdsLocationIdAsync(CancellationToken cancellationToken)
    {
        const string sql = "select top (1) Id from dbo.TDSLocationMaster order by Id;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 1);
    }

    private async Task<string> GetDefaultTdsLocationNameAsync(CancellationToken cancellationToken)
    {
        const string sql = "select top (1) Name from dbo.TDSLocationMaster order by Id;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return Convert.ToString(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))?.Trim() ?? string.Empty;
    }

    private static decimal ReadDecimal(SqlDataReader reader, string columnName)
    {
        return reader[columnName] == DBNull.Value ? 0m : Convert.ToDecimal(reader[columnName]);
    }

    private static string QuoteIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) || !SafeIdentifierPattern.IsMatch(identifier))
        {
            throw new DataAccessException("Unsafe SQL identifier detected during tax workspace persistence.");
        }

        var builder = new StringBuilder(identifier.Length + 2);
        builder.Append('[');
        builder.Append(identifier);
        builder.Append(']');
        return builder.ToString();
    }
}
