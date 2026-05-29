using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class AdjustmentComponentRepository : IAdjustmentComponentRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AdjustmentComponentRepository> _logger;

    public AdjustmentComponentRepository(IConfiguration configuration, ILogger<AdjustmentComponentRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AdjustmentComponentMetadataRecord>> GetComponentsAsync(
        int payGroupId,
        int componentTypeId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               CM.Id as ComponentId,
                               CM.ShortName as ComponentCode,
                               CM.Name as ComponentName,
                               cast(1 as bit) as AllowNegative,
                               row_number() over (
                                   order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName
                               ) as DisplayOrder,
                               isnull(CM.RoundOffValue, 2) as DecimalPrecision
                           from dbo.PayGroupDetails PGD
                           inner join dbo.ComponentMaster CM
                               on CM.Id = PGD.ComponentId
                           where PGD.PayGroupId = @PayGroupId
                             and CM.ComponentTypeId = @ComponentTypeId
                             and isnull(CM.ChkImport, 0) = 1
                           order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName;
                           """;

        try
        {
            var rows = new List<AdjustmentComponentMetadataRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ComponentTypeId", componentTypeId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new AdjustmentComponentMetadataRecord
                {
                    ComponentId = Convert.ToInt32(reader["ComponentId"]),
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentName = reader["ComponentName"]?.ToString()?.Trim() ?? string.Empty,
                    AllowNegative = reader["AllowNegative"] != DBNull.Value && Convert.ToBoolean(reader["AllowNegative"]),
                    DisplayOrder = Convert.ToInt32(reader["DisplayOrder"]),
                    DecimalPrecision = Convert.ToInt32(reader["DecimalPrecision"])
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Adjustment import component lookup failed for pay group {PayGroupId} and component type {ComponentTypeId}",
                payGroupId,
                componentTypeId);
            throw new DataAccessException("Unable to load adjustment import components.", ex);
        }
    }

    public async Task<IReadOnlySet<string>> GetComponentCatalogAsync(
        int componentTypeId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select CM.ShortName as ComponentCode
                           from dbo.ComponentMaster CM
                           where CM.ComponentTypeId = @ComponentTypeId
                             and isnull(CM.ChkImport, 0) = 1;
                           """;

        try
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@ComponentTypeId", componentTypeId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var componentCode = reader["ComponentCode"]?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(componentCode))
                {
                    result.Add(componentCode);
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Adjustment import component catalog lookup failed for component type {ComponentTypeId}", componentTypeId);
            throw new DataAccessException("Unable to load adjustment component catalog.", ex);
        }
    }
}
