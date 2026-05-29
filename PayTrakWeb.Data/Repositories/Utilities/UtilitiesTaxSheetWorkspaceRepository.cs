using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Repositories.Utilities;

public sealed class UtilitiesTaxSheetWorkspaceRepository : IUtilitiesTaxSheetWorkspaceRepository
{
    private readonly string _connectionString;
    private readonly ILogger<UtilitiesTaxSheetWorkspaceRepository> _logger;

    private static readonly IReadOnlyDictionary<string, (string TableName, string ColumnName)> FilterMap =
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

    public UtilitiesTaxSheetWorkspaceRepository(
        IConfiguration configuration,
        ILogger<UtilitiesTaxSheetWorkspaceRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TaxSheetFilterValueRecord>> GetFilterValuesAsync(
        string filterKey,
        CancellationToken cancellationToken = default)
    {
        if (!FilterMap.TryGetValue(filterKey?.Trim() ?? string.Empty, out var filterDefinition))
        {
            return [];
        }

        var sql = $"""
                    select cast(Id as nvarchar(50)) as Value,
                           ltrim(rtrim(isnull(ShortName, cast(Id as nvarchar(50))))) as Label
                    from dbo.{filterDefinition.TableName}
                    order by Label;
                    """;

        try
        {
            var rows = new List<TaxSheetFilterValueRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new TaxSheetFilterValueRecord
                {
                    Value = reader["Value"]?.ToString()?.Trim() ?? string.Empty,
                    Label = reader["Label"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Sheet filter values for {FilterKey}", filterKey);
            throw new DataAccessException("Unable to load filter values for Tax Sheet.", ex);
        }
    }

    public async Task<IReadOnlyList<TaxSheetEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        int activeStatusId,
        TaxSheetEmployeeFilterRecord filter,
        CancellationToken cancellationToken = default)
    {
        var sql = BuildEmployeeSql(filter, activeStatusId);

        try
        {
            var rows = new List<TaxSheetEmployeeRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ActiveStatusId", activeStatusId);
            command.Parameters.AddWithValue("@WagePeriodStartDate", filter.WagePeriodStartDate);

            if (filter.SelectionMode.Equals("Selection", StringComparison.OrdinalIgnoreCase))
            {
                command.Parameters.AddWithValue("@EmployeeCodes", string.Join(",", filter.EmployeeCodes));
            }

            if (filter.SelectionMode.Equals("Filter", StringComparison.OrdinalIgnoreCase))
            {
                command.Parameters.AddWithValue("@FilterValue", filter.FilterValue ?? string.Empty);
            }

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new TaxSheetEmployeeRecord
                {
                    EmployeeCode = reader["EmpCode"]?.ToString()?.Trim() ?? string.Empty,
                    EmployeeName = reader["EmployeeName"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Sheet employees for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for Tax Sheet.", ex);
        }
    }

    public async Task<IReadOnlyList<TaxHeaderMetadataRecord>> GetTaxHeaderMetadataAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = new List<TaxHeaderMetadataRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("uspgetTaxPaySheetHeader", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new TaxHeaderMetadataRecord
                {
                    ShortName = reader["ShortName"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentType = reader["ComponentType"]?.ToString()?.Trim() ?? string.Empty,
                    SequenceOrder = reader["SequenceOrder"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["SequenceOrder"]),
                    TaxSheet = reader["Taxsheet"] != DBNull.Value && Convert.ToBoolean(reader["Taxsheet"]),
                    OneTimeTax = reader["OneTimeTax"] != DBNull.Value && Convert.ToBoolean(reader["OneTimeTax"]),
                    TaxArrear = reader["TaxArrear"] != DBNull.Value && Convert.ToBoolean(reader["TaxArrear"])
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load Tax Sheet header metadata.");
            throw new DataAccessException("Unable to load Tax Sheet metadata.", ex);
        }
    }

    private static string BuildEmployeeSql(TaxSheetEmployeeFilterRecord filter, int activeStatusId)
    {
        var baseSql = """
                      select EmpCode,
                             ltrim(rtrim(concat(isnull(Name, ''), ' ', isnull(MiddleName, ''), ' ', isnull(LastName, '')))) as EmployeeName
                      from dbo.Employees
                      where PayGroupId = @PayGroupId
                      
                      """;

        var availabilitySql = """
                              and isnull(ActiveStatusId, 0) = @ActiveStatusId
                              
                              """;

        var modeSql = filter.SelectionMode switch
        {
            "Selection" => """
                           and EmpCode in (
                               select ltrim(rtrim(cola))
                               from dbo.split(@EmployeeCodes, ',')
                           )
                           """,
            "Filter" when FilterMap.TryGetValue(filter.FilterColumn ?? string.Empty, out var filterDefinition) =>
                $" and {filterDefinition.ColumnName} = @FilterValue ",
            _ => string.Empty
        };

        return $"{baseSql}{availabilitySql}{modeSql} order by EmpCode;";
    }
}
