using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Common.Models;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;

namespace PayTrakWeb.Data.Repositories;

public sealed class SalaryDetailRepository : ISalaryDetailRepository
{
    private const string ProcessTableName = "EmpToProcess";

    private readonly string _connectionString;
    private readonly DataAccessOptions _options;
    private readonly ILogger<SalaryDetailRepository> _logger;

    public SalaryDetailRepository(
        IConfiguration configuration,
        IOptions<DataAccessOptions> options,
        ILogger<SalaryDetailRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<DataSet> GetLookupMastersAsync(int? payGroupId, CancellationToken cancellationToken = default)
    {
        const string query = """
                             select Id, ShortName as Name
                             from PayGroupMaster
                             order by ShortName;

                             select top 1 Id, Name, WageDateFrom, WageDateTo
                             from PayGroupMaster
                             where Id = @PayGroupId;
                             """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId.GetValueOrDefault());
            var dataSet = new DataSet();
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(dataSet);
            return dataSet;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail lookups failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load salary detail lookup data.", ex);
        }
    }

    public async Task<DataTable> GetEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string query = """
                             select Id, EmpCode, Name
                             from Employees
                             where PayGroupId = @PayGroupId
                             order by EmpCode;
                             """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);

            return await LoadTableAsync(command, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load employees for the selected pay group.", ex);
        }
    }

    public async Task<IReadOnlyList<string>> GetComponentDefinitionsAsync(
        PayrollModeConfiguration mode,
        int payGroupId,
        CancellationToken cancellationToken = default)
    {
        const string query = """
                             select CM.ShortName
                             from PayGroupDetails PGD
                             inner join ComponentMaster CM
                                 on CM.Id = PGD.ComponentId
                             where PGD.PayGroupId = @PayGroupId
                               and CM.ComponentTypeId = @ComponentTypeId
                               and CM.CalculationTypeId = @CalculationTypeId
                               and isnull(CM.ChkImport, 0) = 1
                             order by isnull(CM.DataTypeId, 0), isnull(CM.SequenceOrder, 0), CM.ShortName;
                             """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ComponentTypeId", mode.ComponentTypeId);
            command.Parameters.AddWithValue("@CalculationTypeId", mode.CalculationTypeId);

            var table = await LoadTableAsync(command, cancellationToken);
            return table.Rows.Cast<DataRow>()
                .Select(row => row["ShortName"]?.ToString()?.Trim())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList()!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail component lookup failed for mode {Mode} and pay group {PayGroupId}", mode.Mode, payGroupId);
            throw new DataAccessException("Unable to load component definitions.", ex);
        }
    }

    public async Task<DataTable> GetSalaryDetailsAsync(
        PayrollModeConfiguration mode,
        int payGroupId,
        string employeeCodes,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var procedureName = string.IsNullOrWhiteSpace(employeeCodes)
                ? mode.RetrieveAllStoredProcedure
                : mode.RetrieveStoredProcedure;

            await using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@pTableName", ResolveTableName(mode));
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);
            command.Parameters.AddWithValue("@ComponentType", mode.ComponentTypeId);
            command.Parameters.AddWithValue("@CalculationTypeId", mode.CalculationTypeId);
            command.Parameters.AddWithValue("@WageDateFrom", from);
            command.Parameters.AddWithValue("@WageDateTo", to);

            if (!string.IsNullOrWhiteSpace(employeeCodes))
            {
                command.Parameters.AddWithValue("@EmpCode", employeeCodes);
            }

            return await LoadTableAsync(command, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Salary detail grid lookup failed for mode {Mode}, pay group {PayGroupId}, employees {EmployeeCodes}",
                mode.Mode,
                payGroupId,
                employeeCodes);
            throw new DataAccessException("Unable to load salary details.", ex);
        }
    }

    public async Task SaveEmployeesToProcessAsync(int payGroupId, IReadOnlyCollection<string> employeeCodes, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                await using (var deleteCommand = new SqlCommand($"delete from {ProcessTableName} where PayGroupId = @PayGroupId", connection, (SqlTransaction)transaction))
                {
                    deleteCommand.Parameters.AddWithValue("@PayGroupId", payGroupId);
                    await deleteCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                foreach (var employeeCode in employeeCodes)
                {
                    await using var insertCommand = new SqlCommand(
                        $"insert into {ProcessTableName} (PayGroupId, EmpCode) values (@PayGroupId, @EmpCode)",
                        connection,
                        (SqlTransaction)transaction);
                    insertCommand.Parameters.AddWithValue("@PayGroupId", payGroupId);
                    insertCommand.Parameters.AddWithValue("@EmpCode", employeeCode);
                    await insertCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Salary detail save failed for pay group {PayGroupId}", payGroupId);
                throw;
            }
        }
        catch (Exception ex) when (ex is not DataAccessException)
        {
            _logger.LogError(ex, "Salary detail save failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to save employee selections.", ex);
        }
    }

    public async Task<DataTable> LoadEmployeesToProcessAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        const string query = """
                             select p.EmpCode, e.Name as EmpName
                             from EmpToProcess p
                             inner join Employees e
                                 on e.EmpCode = p.EmpCode
                                and e.PayGroupId = p.PayGroupId
                             where p.PayGroupId = @PayGroupId
                             order by p.EmpCode;
                             """;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PayGroupId", payGroupId);

            return await LoadTableAsync(command, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Salary detail saved employee lookup failed for pay group {PayGroupId}", payGroupId);
            throw new DataAccessException("Unable to load saved employee selections.", ex);
        }
    }

    private static string ResolveTableName(PayrollModeConfiguration mode)
    {
        return mode.SourceTableName;
    }

    private static async Task<DataTable> LoadTableAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var table = new DataTable();
        table.Load(reader);
        return table;
    }
}
