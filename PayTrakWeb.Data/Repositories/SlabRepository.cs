using System.Data;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Repositories;

public sealed class SlabRepository : ISlabRepository
{
    private readonly string _connectionString;
    private readonly DataAccessOptions _options;
    private readonly ILogger<SlabRepository> _logger;

    public SlabRepository(
        IConfiguration configuration,
        IOptions<DataAccessOptions> options,
        ILogger<SlabRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<LookupItemModel>> GetPtLocationsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.SlabPtLocationListStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.SlabPtLocationListStoredProcedure, cancellationToken);
            return ReadLookup(reader);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Slab PT location lookup load failed");
            throw new DataAccessException("Unable to load PT locations.", ex);
        }
    }

    public async Task<IReadOnlyList<LookupItemModel>> GetSlabTypesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.SlabTypeListStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.SlabTypeListStoredProcedure, cancellationToken);
            return ReadLookup(reader);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Slab type lookup load failed");
            throw new DataAccessException("Unable to load slab types.", ex);
        }
    }

    public async Task<IReadOnlyList<SlabSearchModel>> SearchSlabsAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.SearchSlabsStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@SearchText", DbValue(searchText));

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.SearchSlabsStoredProcedure, cancellationToken);
            var result = new List<SlabSearchModel>();

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new SlabSearchModel
                {
                    Id = ToInt(reader["Id"]),
                    PTLocationId = ToInt(reader["PTLocationId"]),
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                    SlabType = reader["SlabType"]?.ToString() ?? string.Empty,
                    SlabTypeName = reader["SlabTypeName"]?.ToString() ?? string.Empty,
                    Month1 = reader["Month1"]?.ToString() ?? string.Empty,
                    Month2 = reader["Month2"]?.ToString() ?? string.Empty,
                    Purpose = reader["Purpose"]?.ToString() ?? string.Empty,
                    Gender = reader["Gender"]?.ToString() ?? string.Empty,
                    RangeCount = ToInt(reader["RangeCount"])
                });
            }

            return result;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Slab search failed");
            throw new DataAccessException("Unable to load slab records.", ex);
        }
    }

    public async Task<SlabMasterModel?> GetSlabByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await GetSlabAsync(id, null, cancellationToken);
    }

    public async Task<SlabMasterModel?> GetSlabByShortNameAsync(string shortName, CancellationToken cancellationToken = default)
    {
        return await GetSlabAsync(null, shortName, cancellationToken);
    }

    public async Task<int> SaveAsync(SlabMasterModel slab, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.SaveSlabStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", slab.Id);
            command.Parameters.AddWithValue("@PTLocationId", slab.PTLocationId <= 0 ? DBNull.Value : slab.PTLocationId);
            command.Parameters.AddWithValue("@Name", slab.Name ?? string.Empty);
            command.Parameters.AddWithValue("@ShortName", slab.ShortName ?? string.Empty);
            command.Parameters.AddWithValue("@SlabType", slab.SlabType ?? string.Empty);
            command.Parameters.AddWithValue("@Month1", slab.Month1 ?? string.Empty);
            command.Parameters.AddWithValue("@Month2", slab.Month2 ?? string.Empty);
            command.Parameters.AddWithValue("@Purpose", slab.Purpose ?? string.Empty);
            command.Parameters.AddWithValue("@SlabDetailsXml", SerializeDetails(slab.SlabDetails));

            var result = await ExecuteScalarOrThrowAsync(command, _options.SaveSlabStoredProcedure, cancellationToken);
            return Convert.ToInt32(result);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Slab save failed for {ShortName}", slab.ShortName);
            throw new DataAccessException("Unable to save slab.", ex);
        }
    }

    private async Task<SlabMasterModel?> GetSlabAsync(int? id, string? shortName, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(_options.GetSlabByIdStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@Id", id.HasValue ? id.Value : DBNull.Value);
            command.Parameters.AddWithValue("@ShortName", DbValue(shortName));

            await using var reader = await ExecuteReaderOrThrowAsync(command, _options.GetSlabByIdStoredProcedure, cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            var slab = new SlabMasterModel
            {
                Id = ToInt(reader["Id"]),
                PTLocationId = ToInt(reader["PTLocationId"]),
                Name = reader["Name"]?.ToString() ?? string.Empty,
                ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                SlabType = reader["SlabType"]?.ToString() ?? string.Empty,
                Month1 = reader["Month1"]?.ToString() ?? string.Empty,
                Month2 = reader["Month2"]?.ToString() ?? string.Empty,
                Purpose = reader["Purpose"]?.ToString() ?? string.Empty
            };

            slab.SlabDetails = (await GetSlabRangesAsync(slab.Id, cancellationToken)).ToList();
            return slab;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            if (id.HasValue)
            {
                _logger.LogError(ex, "Slab get-by-id failed for {SlabId}", id.Value);
            }
            else
            {
                _logger.LogError(ex, "Slab get-by-short-name failed for {ShortName}", shortName);
            }

            throw new DataAccessException("Unable to load slab details.", ex);
        }
    }

    private async Task<IReadOnlyList<SlabMasterDetailModel>> GetSlabRangesAsync(int slabId, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(_options.GetSlabRangesStoredProcedure, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@SlabId", slabId);

        await using var reader = await ExecuteReaderOrThrowAsync(command, _options.GetSlabRangesStoredProcedure, cancellationToken);
        var ranges = new List<SlabMasterDetailModel>();

        while (await reader.ReadAsync(cancellationToken))
        {
            ranges.Add(new SlabMasterDetailModel
            {
                Id = ToInt(reader["Id"]),
                SlabId = ToInt(reader["SlabId"]),
                Lower = ToDecimal(reader["Lower"]),
                Higher = ToDecimal(reader["Higher"]),
                PAge = ToDecimal(reader["PAge"]),
                Value = ToDecimal(reader["Value"]),
                Gender = reader["Gender"]?.ToString() ?? string.Empty,
                MinAge = ToDecimal(reader["MinAge"]),
                MaxAge = ToDecimal(reader["MaxAge"]),
                EmployeeStatusId = ToInt(reader["EmployeeStatus"]),
                IsToBeDeleted = false
            });
        }

        return ranges;
    }

    private static IReadOnlyList<LookupItemModel> ReadLookup(SqlDataReader reader)
    {
        var result = new List<LookupItemModel>();

        while (reader.Read())
        {
            result.Add(new LookupItemModel
            {
                Id = ToInt(reader["Id"]),
                Name = reader["Name"]?.ToString() ?? string.Empty
            });
        }

        return result;
    }

    private static string SerializeDetails(IEnumerable<SlabMasterDetailModel> details)
    {
        var document = new XElement("details",
            details.Select(detail => new XElement("detail",
                new XElement("Id", detail.Id),
                new XElement("Lower", detail.Lower),
                new XElement("Higher", detail.Higher),
                new XElement("PAge", detail.PAge),
                new XElement("Value", detail.Value),
                new XElement("Gender", detail.Gender ?? string.Empty),
                new XElement("MinAge", detail.MinAge),
                new XElement("MaxAge", detail.MaxAge),
                new XElement("EmployeeStatusId", detail.EmployeeStatusId),
                new XElement("IsToBeDeleted", detail.IsToBeDeleted))));

        return document.ToString(SaveOptions.DisableFormatting);
    }

    private static async Task<SqlDataReader> ExecuteReaderOrThrowAsync(SqlCommand command, string procedureName, CancellationToken cancellationToken)
    {
        try
        {
            return await command.ExecuteReaderAsync(cancellationToken);
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            throw new InvalidOperationException($"Required stored procedure {procedureName} not found", ex);
        }
    }

    private static async Task<object> ExecuteScalarOrThrowAsync(SqlCommand command, string procedureName, CancellationToken cancellationToken)
    {
        try
        {
            return (await command.ExecuteScalarAsync(cancellationToken)) ?? 0;
        }
        catch (SqlException ex) when (IsMissingStoredProcedure(ex))
        {
            throw new InvalidOperationException($"Required stored procedure {procedureName} not found", ex);
        }
    }

    private static bool IsMissingStoredProcedure(SqlException ex)
    {
        return ex.Number == 2812;
    }

    private static object DbValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
    }

    private static int ToInt(object? value)
    {
        return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
    }

    private static decimal ToDecimal(object? value)
    {
        return value == null || value == DBNull.Value ? 0 : Convert.ToDecimal(value);
    }
}
