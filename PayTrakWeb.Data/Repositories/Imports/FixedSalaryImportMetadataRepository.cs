using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class FixedSalaryImportMetadataRepository : IFixedSalaryImportMetadataRepository
{
    private readonly string _connectionString;
    private readonly ILogger<FixedSalaryImportMetadataRepository> _logger;

    public FixedSalaryImportMetadataRepository(IConfiguration configuration, ILogger<FixedSalaryImportMetadataRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<IReadOnlyList<FixedSalaryImportComponentRecord>> GetImportableComponentsAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select
                               CM.ShortName as ComponentCode,
                               CM.ShortName as HeaderText,
                               row_number() over (
                                   order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName
                               ) as DisplayOrder
                           from PayGroupDetails PGD
                           inner join ComponentMaster CM
                               on CM.Id = PGD.ComponentId
                           inner join sys.columns SC
                               on SC.object_id = object_id('dbo.EmpFixedSalaryMaster')
                              and SC.name = CM.ShortName
                           inner join sys.types ST
                               on ST.user_type_id = SC.user_type_id
                           where PGD.PayGroupId = @PayGroupId
                             and isnull(CM.ChkImport, 0) = 1
                             and CM.CalculationTypeId = 1
                             and ST.name in ('decimal', 'numeric', 'int', 'smallint', 'tinyint', 'bigint', 'float', 'real', 'money', 'smallmoney')
                           order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName;
                           """;

        try
        {
            var rows = new List<FixedSalaryImportComponentRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                rows.Add(new FixedSalaryImportComponentRecord
                {
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    HeaderText = reader["HeaderText"]?.ToString()?.Trim() ?? string.Empty,
                    DisplayOrder = Convert.ToInt32(reader["DisplayOrder"])
                });
            }

            return rows;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fixed salary import component lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load importable fixed salary components.", ex);
        }
    }

    public async Task<IReadOnlySet<string>> GetEmployeeCodesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select EmpCode
                           from Employees
                           where PayGroupId = @PayGroupId;
                           """;

        try
        {
            var employeeCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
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
                    employeeCodes.Add(employeeCode);
                }
            }

            return employeeCodes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fixed salary import employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load fixed salary import employees.", ex);
        }
    }
}
