using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Repositories.Transactions;

public sealed class DeclarationEntryRepository : IDeclarationEntryRepository
{
    private static readonly string[] MonthColumns = ["APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"];
    private readonly string _connectionString;
    private readonly ILogger<DeclarationEntryRepository> _logger;

    public DeclarationEntryRepository(IConfiguration configuration, ILogger<DeclarationEntryRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<DeclarationEmployeeRecord>> GetEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  EmpCode,
                                  ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                           from dbo.Employees
                           where PayGroupId = @PayGroupId
                             and isnull(ActiveStatusId, 0) <> 2
                           order by EmpCode;
                           """;

        try
        {
            var rows = new List<DeclarationEmployeeRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(MapEmployee(reader));
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Declaration employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees.", ex);
        }
    }

    public async Task<DeclarationEmployeeRecord?> GetEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select top (1) Id,
                                  EmpCode,
                                  ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                           from dbo.Employees
                           where PayGroupId = @PayGroupId
                             and EmpCode = @EmployeeCode;
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode.Trim());
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            return await reader.ReadAsync(cancellationToken).ConfigureAwait(false) ? MapEmployee(reader) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Declaration employee validation failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to validate employee.", ex);
        }
    }

    public async Task<IReadOnlyList<LicDetailRecord>> GetLicDetailsAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select ld.Id,
                                  ld.EmpCode,
                                  ltrim(rtrim(concat(isnull(e.Name, ''), ' ', isnull(e.MiddleName, ''), ' ', isnull(e.LastName, '')))) as EmployeeName,
                                  ld.PayGroupId,
                                  ld.PolicyNumber,
                                  ld.CommencementDate,
                                  ld.MaturityDate,
                                  ld.PremiumAmount,
                                  ld.SumAssuredValue,
                                  ld.Monthly,
                                  ld.Quartly,
                                  ld.Halfly,
                                  ld.Yearly,
                                  ld.IsProcessed,
                                  ld.IsDeleted
                           from dbo.LICDeductDetails ld
                           left join dbo.Employees e on e.EmpCode = ld.EmpCode and e.PayGroupId = ld.PayGroupId
                           where ld.PayGroupId = @PayGroupId
                             and ld.EmpCode = @EmployeeCode
                             and isnull(ld.IsDeleted, 0) = 0
                           order by ld.PolicyNumber;
                           """;

        try
        {
            var rows = new List<LicDetailRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode.Trim());
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new LicDetailRecord
                {
                    Id = ReadInt64(reader, "Id"),
                    EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty,
                    PayGroupId = ReadInt32(reader, "PayGroupId"),
                    PolicyNumber = reader["PolicyNumber"]?.ToString()?.Trim() ?? string.Empty,
                    CommencementDate = ReadNullableDateTime(reader, "CommencementDate"),
                    MaturityDate = ReadNullableDateTime(reader, "MaturityDate"),
                    PremiumAmount = ReadDecimal(reader, "PremiumAmount"),
                    SumAssuredValue = ReadDecimal(reader, "SumAssuredValue"),
                    Monthly = ReadBoolean(reader, "Monthly"),
                    Quarterly = ReadBoolean(reader, "Quartly"),
                    HalfYearly = ReadBoolean(reader, "Halfly"),
                    Yearly = ReadBoolean(reader, "Yearly"),
                    IsProcessed = ReadBoolean(reader, "IsProcessed"),
                    IsDeleted = ReadBoolean(reader, "IsDeleted")
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LIC details lookup failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to load LIC details.", ex);
        }
    }

    public async Task SaveLicDetailsAsync(IReadOnlyList<LicDetailRecord> records, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                foreach (var record in records.Where(item => !string.IsNullOrWhiteSpace(item.PolicyNumber)))
                {
                    if (record.Id > 0)
                    {
                        await UpdateLicDetailAsync(connection, transaction, record, cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        await InsertLicDetailAsync(connection, transaction, record, cancellationToken).ConfigureAwait(false);
                    }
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
            _logger.LogError(ex, "LIC details save failed");
            throw new DataAccessException("Unable to save LIC details.", ex);
        }
    }

    public async Task<RentReceiptRecord> GetRentReceiptAsync(
        int payGroupId,
        string employeeCode,
        int financialYear,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select APR, MAY, JUN, JUL, AUG, SEP, OCT, NOV, DEC, JAN, FEB, MAR, DeclProof
                           from dbo.RentDeclProof
                           where EmpCode = @EmployeeCode
                             and PayGroupId = @PayGroupId
                             and year(FYDateFrom) = @FinancialYear
                           order by DeclProof;
                           """;

        try
        {
            var employee = await GetEmployeeAsync(payGroupId, employeeCode, cancellationToken).ConfigureAwait(false);
            var result = CreateEmptyRentReceipt(payGroupId, employeeCode, financialYear, employee?.EmployeeName ?? string.Empty);

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode.Trim());
            command.Parameters.AddWithValue("@FinancialYear", financialYear);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var target = string.Equals(reader["DeclProof"]?.ToString()?.Trim(), "P", StringComparison.OrdinalIgnoreCase)
                    ? result.Proof
                    : result.Declared;
                foreach (var month in MonthColumns)
                {
                    target[month] = ReadDecimal(reader, month);
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rent receipt lookup failed for {EmployeeCode}", employeeCode);
            throw new DataAccessException("Unable to load rent receipt details.", ex);
        }
    }

    public async Task SaveRentReceiptAsync(RentReceiptRecord record, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                await UpsertRentRowAsync(connection, transaction, record, "D", record.Declared, cancellationToken).ConfigureAwait(false);
                await UpsertRentRowAsync(connection, transaction, record, "P", record.Proof, cancellationToken).ConfigureAwait(false);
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
            _logger.LogError(ex, "Rent receipt save failed for {EmployeeCode}", record.EmployeeCode);
            throw new DataAccessException("Unable to save rent receipt details.", ex);
        }
    }

    private static async Task InsertLicDetailAsync(SqlConnection connection, SqlTransaction transaction, LicDetailRecord record, CancellationToken cancellationToken)
    {
        const string sql = """
                           insert into dbo.LICDeductDetails
                           (
                               EmpCode, PayGroupId, PolicyNumber, CommencementDate, MaturityDate,
                               ModeofPayment, PremiumAmount, SumAssuredValue,
                               Monthly, Quartly, Halfly, Yearly, IsProcessed, IsDeleted
                           )
                           values
                           (
                               @EmployeeCode, @PayGroupId, @PolicyNumber, @CommencementDate, @MaturityDate,
                               @ModeofPayment, @PremiumAmount, @SumAssuredValue,
                               @Monthly, @Quarterly, @HalfYearly, @Yearly, 0, 0
                           );
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        AddLicParameters(command, record);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task UpdateLicDetailAsync(SqlConnection connection, SqlTransaction transaction, LicDetailRecord record, CancellationToken cancellationToken)
    {
        const string sql = """
                           update dbo.LICDeductDetails
                           set EmpCode = @EmployeeCode,
                               PayGroupId = @PayGroupId,
                               PolicyNumber = @PolicyNumber,
                               CommencementDate = @CommencementDate,
                               MaturityDate = @MaturityDate,
                               ModeofPayment = @ModeofPayment,
                               PremiumAmount = @PremiumAmount,
                               SumAssuredValue = @SumAssuredValue,
                               Monthly = @Monthly,
                               Quartly = @Quarterly,
                               Halfly = @HalfYearly,
                               Yearly = @Yearly,
                               IsDeleted = @IsDeleted
                           where Id = @Id;
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        AddLicParameters(command, record);
        command.Parameters.AddWithValue("@Id", record.Id);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task UpsertRentRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        RentReceiptRecord record,
        string declarationProof,
        IReadOnlyDictionary<string, decimal> values,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           if not exists
                           (
                               select 1
                               from dbo.RentDeclProof
                               where EmpCode = @EmployeeCode
                                 and PayGroupId = @PayGroupId
                                 and FYDateFrom = @FYDateFrom
                                 and FYDateTo = @FYDateTo
                                 and DeclProof = @DeclProof
                           )
                           begin
                               insert into dbo.RentDeclProof
                               (
                                   EmpCode, PayGroupId, FYDateFrom, FYDateTo,
                                   APR, MAY, JUN, JUL, AUG, SEP, OCT, NOV, DEC, JAN, FEB, MAR,
                                   DeclProof, IsClosed, IsProcessed
                               )
                               values
                               (
                                   @EmployeeCode, @PayGroupId, @FYDateFrom, @FYDateTo,
                                   0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                                   @DeclProof, 0, 0
                               );
                           end;

                           update dbo.RentDeclProof
                           set APR = @APR,
                               MAY = @MAY,
                               JUN = @JUN,
                               JUL = @JUL,
                               AUG = @AUG,
                               SEP = @SEP,
                               OCT = @OCT,
                               NOV = @NOV,
                               DEC = @DEC,
                               JAN = @JAN,
                               FEB = @FEB,
                               MAR = @MAR,
                               PayGroupId = @PayGroupId
                           where EmpCode = @EmployeeCode
                             and PayGroupId = @PayGroupId
                             and FYDateFrom = @FYDateFrom
                             and FYDateTo = @FYDateTo
                             and DeclProof = @DeclProof;
                           """;

        await using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
        command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
        command.Parameters.AddWithValue("@FYDateFrom", new DateTime(record.FinancialYear, 4, 1));
        command.Parameters.AddWithValue("@FYDateTo", new DateTime(record.FinancialYear + 1, 3, 31));
        command.Parameters.AddWithValue("@DeclProof", declarationProof);
        foreach (var month in MonthColumns)
        {
            command.Parameters.AddWithValue("@" + month, values.TryGetValue(month, out var value) ? value : 0);
        }

        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static void AddLicParameters(SqlCommand command, LicDetailRecord record)
    {
        command.Parameters.AddWithValue("@EmployeeCode", record.EmployeeCode);
        command.Parameters.AddWithValue("@PayGroupId", record.PayGroupId);
        command.Parameters.AddWithValue("@PolicyNumber", record.PolicyNumber.Trim());
        command.Parameters.AddWithValue("@CommencementDate", record.CommencementDate.HasValue ? record.CommencementDate.Value.Date : DBNull.Value);
        command.Parameters.AddWithValue("@MaturityDate", record.MaturityDate.HasValue ? record.MaturityDate.Value.Date : DBNull.Value);
        command.Parameters.AddWithValue("@ModeofPayment", DBNull.Value);
        command.Parameters.AddWithValue("@PremiumAmount", record.PremiumAmount);
        command.Parameters.AddWithValue("@SumAssuredValue", record.SumAssuredValue);
        command.Parameters.AddWithValue("@Monthly", record.Monthly);
        command.Parameters.AddWithValue("@Quarterly", record.Quarterly);
        command.Parameters.AddWithValue("@HalfYearly", record.HalfYearly);
        command.Parameters.AddWithValue("@Yearly", record.Yearly);
        command.Parameters.AddWithValue("@IsDeleted", record.IsDeleted);
    }

    private static RentReceiptRecord CreateEmptyRentReceipt(int payGroupId, string employeeCode, int financialYear, string employeeName)
    {
        var record = new RentReceiptRecord
        {
            PayGroupId = payGroupId,
            EmployeeCode = employeeCode.Trim(),
            EmployeeName = employeeName,
            FinancialYear = financialYear
        };

        foreach (var month in MonthColumns)
        {
            record.Declared[month] = 0;
            record.Proof[month] = 0;
        }

        return record;
    }

    private static DeclarationEmployeeRecord MapEmployee(SqlDataReader reader)
    {
        return new DeclarationEmployeeRecord
        {
            Id = ReadInt32(reader, "Id"),
            EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
            EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty
        };
    }

    private static int ReadInt32(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToInt32(reader[name]);
    }

    private static long ReadInt64(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToInt64(reader[name]);
    }

    private static decimal ReadDecimal(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? 0 : Convert.ToDecimal(reader[name]);
    }

    private static bool ReadBoolean(SqlDataReader reader, string name)
    {
        return reader[name] != DBNull.Value && Convert.ToBoolean(reader[name]);
    }

    private static DateTime? ReadNullableDateTime(SqlDataReader reader, string name)
    {
        return reader[name] == DBNull.Value ? null : Convert.ToDateTime(reader[name]);
    }
}
