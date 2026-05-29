using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Repositories;

public sealed class EmployeeLookupRepository : IEmployeeLookupRepository
{
    private readonly string _connectionString;
    private readonly ILogger<EmployeeLookupRepository> _logger;

    public EmployeeLookupRepository(
        IConfiguration configuration,
        ILogger<EmployeeLookupRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<EmployeeLookupRecord>> SearchAsync(
        int payGroupId,
        string? searchText = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id,
                                  EmpCode,
                                  ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                           from dbo.Employees
                           where PayGroupId = @PayGroupId
                             and (@ActiveOnly = 0 or isnull(ActiveStatusId, 0) <> 2)
                             and (
                                 @SearchText = ''
                                 or EmpCode like @SearchLike
                                 or ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) like @SearchLike
                             )
                           order by EmpCode;
                           """;

        try
        {
            var rows = new List<EmployeeLookupRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddCommonParameters(command, payGroupId, searchText, activeOnly);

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
            _logger.LogError(ex, "Employee lookup search failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for the selected pay group.", ex);
        }
    }

    public async Task<EmployeeLookupRecord?> GetByCodeAsync(
        int payGroupId,
        string employeeCode,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select top (1) Id,
                                  EmpCode,
                                  ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                           from dbo.Employees
                           where PayGroupId = @PayGroupId
                             and EmpCode = @EmployeeCode
                             and (@ActiveOnly = 0 or isnull(ActiveStatusId, 0) <> 2);
                           """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCode", employeeCode.Trim());
            command.Parameters.AddWithValue("@ActiveOnly", activeOnly ? 1 : 0);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            return await reader.ReadAsync(cancellationToken).ConfigureAwait(false) ? MapEmployee(reader) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee lookup by code failed for pay group {PayGroupId}, employee {EmployeeCode}", payGroupId, employeeCode);
            throw new DataAccessException("Unable to validate the selected employee.", ex);
        }
    }

    private static void AddCommonParameters(SqlCommand command, int payGroupId, string? searchText, bool activeOnly)
    {
        var normalizedSearchText = searchText?.Trim() ?? string.Empty;
        command.Parameters.AddWithValue("@PayGroupId", payGroupId);
        command.Parameters.AddWithValue("@SearchText", normalizedSearchText);
        command.Parameters.AddWithValue("@SearchLike", $"%{normalizedSearchText}%");
        command.Parameters.AddWithValue("@ActiveOnly", activeOnly ? 1 : 0);
    }

    private static EmployeeLookupRecord MapEmployee(SqlDataReader reader)
    {
        return new EmployeeLookupRecord
        {
            Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
            EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
            EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty
        };
    }
}
