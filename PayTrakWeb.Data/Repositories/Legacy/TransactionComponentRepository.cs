using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy;

public sealed class TransactionComponentRepository : ITransactionComponentRepository
{
    private readonly string _connectionString;
    private readonly ILogger<TransactionComponentRepository> _logger;

    public TransactionComponentRepository(
        IConfiguration configuration,
        ILogger<TransactionComponentRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<List<TransactionComponentRecord>> GetComponentsAsync(
        int payGroupId,
        int componentTypeId,
        int? calculationTypeId,
        CancellationToken cancellationToken = default)
    {
        var query = """
                             select
                                 CM.ShortName as ColumnKey,
                                 CM.ShortName as HeaderText,
                                 CM.ShortName as ComponentCode,
                                 CM.ComponentTypeId,
                                 isnull(CM.DataTypeId, 0) as DataTypeId,
                                 row_number() over (
                                     order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName
                                 ) as DisplayOrder
                             from PayGroupDetails PGD
                             inner join ComponentMaster CM
                                 on CM.Id = PGD.ComponentId
                             where PGD.PayGroupId = @PayGroupId
                               and CM.ComponentTypeId = @ComponentTypeId
                               and isnull(CM.ChkImport, 0) = 1
                             """;

        if (calculationTypeId.HasValue && calculationTypeId.Value > 0)
        {
            query += """
                        and CM.CalculationTypeId = @CalculationTypeId
                      """;
        }

        query += """
                  
                  order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName;
                  """;

        try
        {
            var result = new List<TransactionComponentRecord>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ComponentTypeId", componentTypeId);
            if (calculationTypeId.HasValue && calculationTypeId.Value > 0)
            {
                command.Parameters.AddWithValue("@CalculationTypeId", calculationTypeId.Value);
            }

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new TransactionComponentRecord
                {
                    ColumnKey = reader["ColumnKey"]?.ToString()?.Trim() ?? string.Empty,
                    HeaderText = reader["HeaderText"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentCode = reader["ComponentCode"]?.ToString()?.Trim() ?? string.Empty,
                    ComponentTypeId = reader["ComponentTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ComponentTypeId"]),
                    DataTypeId = reader["DataTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DataTypeId"]),
                    DisplayOrder = reader["DisplayOrder"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DisplayOrder"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Transaction component lookup failed for pay group {PayGroupId}, component type {ComponentTypeId}, calculation type {CalculationTypeId}",
                payGroupId,
                componentTypeId,
                calculationTypeId);
            throw new DataAccessException("Unable to load transaction component definitions.", ex);
        }
    }
}
