using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Common;
using PayTrakWeb.Data.Models.Common;

namespace PayTrakWeb.Data.Repositories.Common;

public sealed class EmployeeSearchRepository : IEmployeeSearchRepository
{
    public static readonly IReadOnlyDictionary<string, (string TableName, string ColumnName)> FilterMap =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["BANK"] = ("BankMaster", "Bank"),
            ["CATEGORY"] = ("CategoryMaster", "CategoryId"),
            ["COSTCENTRE"] = ("CostCentreMaster", "CostCentreId"),
            ["DEPARTMENT"] = ("DepartmentMaster", "DepartmentId"),
            ["DESIGNATION"] = ("DesignationMaster", "DesignationId"),
            ["DIVISION"] = ("DivisionMaster", "DivisionId"),
            ["GRADE"] = ("GradeMaster", "GradeId"),
            ["TDS LOCATION"] = ("TDSLocationMaster", "TDSLocationId"),
            ["LEVEL"] = ("LevelMaster", "LevelGroupId"),
            ["LWF SLAB"] = ("LWFSlab", "State"),
            ["LOCATION"] = ("LocationMaster", "LocationId"),
            ["PAYMODE"] = ("PayModeMaster", "PayModeId"),
            ["PROCESS STATUS"] = ("ProcessStatusMaster", "ProcessStatusId"),
            ["LEAVE GROUP"] = ("LeaveGroupMaster", "LeaveGroupId")
        };

    private readonly string _connectionString;
    private readonly ILogger<EmployeeSearchRepository> _logger;

    public EmployeeSearchRepository(
        IConfiguration configuration,
        ILogger<EmployeeSearchRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<EmployeeFilterValueRecord>> GetFilterValuesAsync(
        string filterKey,
        CancellationToken cancellationToken = default)
    {
        if (!FilterMap.TryGetValue(filterKey?.Trim() ?? string.Empty, out var filter))
        {
            return [];
        }

        var sql = $"""
                   select cast(Id as nvarchar(50)) as Value,
                          ltrim(rtrim(isnull(ShortName, cast(Id as nvarchar(50))))) as Label
                   from dbo.{filter.TableName}
                   order by Label;
                   """;

        try
        {
            var rows = new List<EmployeeFilterValueRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new EmployeeFilterValueRecord
                {
                    Value = reader["Value"]?.ToString()?.Trim() ?? string.Empty,
                    Label = reader["Label"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load employee filter values for {FilterKey}", filterKey);
            throw new DataAccessException("Unable to load employee filter values.", ex);
        }
    }

    public async Task<IReadOnlyList<EmployeeSearchRecord>> SearchAsync(
        int payGroupId,
        string selectionMode,
        IReadOnlyCollection<string> employeeCodes,
        string? filterKey,
        string? filterValue,
        string? searchText,
        bool activeOnly,
        int? activeStatusId,
        CancellationToken cancellationToken = default)
    {
        var sql = BuildSearchSql(selectionMode, filterKey);

        try
        {
            var rows = new List<EmployeeSearchRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@EmployeeCodes", string.Join(",", employeeCodes));
            command.Parameters.AddWithValue("@FilterValue", filterValue?.Trim() ?? string.Empty);
            command.Parameters.AddWithValue("@SearchText", searchText?.Trim() ?? string.Empty);
            command.Parameters.AddWithValue("@SearchLike", $"%{searchText?.Trim() ?? string.Empty}%");
            command.Parameters.AddWithValue("@ActiveOnly", activeOnly ? 1 : 0);
            command.Parameters.AddWithValue("@ActiveStatusId", activeStatusId.HasValue ? activeStatusId.Value : DBNull.Value);

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new EmployeeSearchRecord
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to search employees for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for the selected scope.", ex);
        }
    }

    private static string BuildSearchSql(string selectionMode, string? filterKey)
    {
        var filterSql = string.Empty;
        if (string.Equals(selectionMode, "Filter", StringComparison.OrdinalIgnoreCase)
            && FilterMap.TryGetValue(filterKey?.Trim() ?? string.Empty, out var filter))
        {
            filterSql = $" and {filter.ColumnName} = @FilterValue ";
        }

        var selectedSql = string.Equals(selectionMode, "Selection", StringComparison.OrdinalIgnoreCase)
            ? """
              and EmpCode in (
                  select ltrim(rtrim(cola))
                  from dbo.split(@EmployeeCodes, ',')
              )
              """
            : string.Empty;

        return $"""
                select Id,
                       EmpCode,
                       ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                from dbo.Employees
                where PayGroupId = @PayGroupId
                  and (@ActiveStatusId is null or isnull(ActiveStatusId, 0) = @ActiveStatusId)
                  and (@ActiveOnly = 0 or isnull(ActiveStatusId, 0) <> 2)
                  and (
                      @SearchText = ''
                      or EmpCode like @SearchLike
                      or ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) like @SearchLike
                  )
                  {selectedSql}
                  {filterSql}
                order by EmpCode;
                """;
    }
}
