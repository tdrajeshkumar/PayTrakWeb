using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class AdjustmentImportReferenceRepository : IAdjustmentImportReferenceRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AdjustmentImportReferenceRepository> _logger;

    public AdjustmentImportReferenceRepository(IConfiguration configuration, ILogger<AdjustmentImportReferenceRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyDictionary<string, int>> GetEmployeeLookupAsync(
        int payGroupId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select E.Id, E.EmpCode
                           from dbo.Employees E
                           where E.PayGroupId = @PayGroupId;
                           """;

        try
        {
            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var employeeCode = reader["EmpCode"]?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(employeeCode))
                {
                    result[employeeCode] = Convert.ToInt32(reader["Id"]);
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment import employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load adjustment import employee references.", ex);
        }
    }

    public async Task<IReadOnlyDictionary<string, EmployeeReferenceRecord>> GetEmployeeDetailsLookupAsync(
        int payGroupId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select E.Id, E.EmpCode, E.Name
                           from dbo.Employees E
                           where E.PayGroupId = @PayGroupId;
                           """;

        try
        {
            var result = new Dictionary<string, EmployeeReferenceRecord>(StringComparer.OrdinalIgnoreCase);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var employeeCode = reader["EmpCode"]?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(employeeCode))
                {
                    continue;
                }

                result[employeeCode] = new EmployeeReferenceRecord
                {
                    EmployeeId = Convert.ToInt32(reader["Id"]),
                    EmployeeCode = employeeCode,
                    EmployeeName = reader["Name"]?.ToString()?.Trim() ?? string.Empty
                };
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment employee detail lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load adjustment employee details.", ex);
        }
    }

    public async Task<IReadOnlyList<ExistingAdjustmentRecord>> GetExistingAdjustmentsAsync(
        int wageMonth,
        int wageYear,
        IReadOnlyCollection<string> employeeCodes,
        IReadOnlyCollection<string> componentCodes,
        CancellationToken cancellationToken = default)
    {
        if (employeeCodes.Count == 0 || componentCodes.Count == 0)
        {
            return [];
        }

        try
        {
            var result = new List<ExistingAdjustmentRecord>();
            var componentCodeList = componentCodes.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var employeeChunks = employeeCodes
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Chunk(1000)
                .ToList();

            foreach (var employeeChunk in employeeChunks)
            {
                var employeeParameters = employeeChunk.Select((_, index) => $"@EmployeeCode{index}").ToList();
                var componentParameters = componentCodeList.Select((_, index) => $"@ComponentCode{index}").ToList();
                var sql = new StringBuilder("""
                                            select SA.EmpCode as EmployeeCode,
                                                   CM.ShortName as ComponentCode,
                                                   SA.Amount
                                            from dbo.SalaryAdjustment SA
                                            inner join dbo.ComponentMaster CM
                                                on CM.Name = SA.ComponentDescription
                                            where SA.[Month] = @WageMonth
                                              and SA.[Year] = @WageYear
                                              and SA.EmpCode in (
                                            """);
                sql.Append(string.Join(", ", employeeParameters));
                sql.AppendLine(")");
                sql.AppendLine("  and CM.ShortName in (");
                sql.Append(string.Join(", ", componentParameters));
                sql.AppendLine(");");

                await using var connection = new SqlConnection(_connectionString);
                await using var command = new SqlCommand(sql.ToString(), connection);
                command.Parameters.AddWithValue("@WageMonth", wageMonth);
                command.Parameters.AddWithValue("@WageYear", wageYear);

                foreach (var pair in employeeChunk.Select((value, index) => new { value, index }))
                {
                    command.Parameters.AddWithValue($"@EmployeeCode{pair.index}", pair.value);
                }

                foreach (var pair in componentCodeList.Select((value, index) => new { value, index }))
                {
                    command.Parameters.AddWithValue($"@ComponentCode{pair.index}", pair.value);
                }

                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
                await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    result.Add(new ExistingAdjustmentRecord
                    {
                        EmployeeCode = reader["EmployeeCode"]?.ToString()?.Trim() ?? string.Empty,
                        ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                        Amount = reader["Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Amount"])
                    });
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Adjustment import existing-commit lookup failed for wage month {WageMonth} and wage year {WageYear}",
                wageMonth,
                wageYear);
            throw new DataAccessException("Unable to load existing salary adjustments.", ex);
        }
    }
}
