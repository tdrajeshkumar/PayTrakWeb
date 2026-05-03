using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Configuration;

namespace PayTrakWeb.Data.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly string? _connectionString;
    private readonly DataAccessOptions _options;
    private readonly ILogger<EmployeeRepository> _logger;

    public EmployeeRepository(
        IConfiguration configuration,
        IOptions<DataAccessOptions> options,
        ILogger<EmployeeRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
        _options = options.Value;
        _logger = logger;
    }

    public async Task<DataTable> GetEmployeesAsync(CancellationToken cancellationToken = default)
    {
        if (_options.UseSampleData || string.IsNullOrWhiteSpace(_connectionString))
        {
            _logger.LogInformation("EmployeeRepository returning sample employee data.");
            return BuildSampleEmployees();
        }

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(_options.EmployeeListStoredProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync(cancellationToken);

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "Database error while executing {StoredProcedure}", _options.EmployeeListStoredProcedure);
            throw new DataAccessException("Unable to load employee data from the database.", exception);
        }
    }

    private static DataTable BuildSampleEmployees()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("EmployeeCode", typeof(string));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Department", typeof(string));
        table.Columns.Add("Status", typeof(string));

        table.Rows.Add(1001, "FIN-001", "Ananya Rao", "Finance", "Active");
        table.Rows.Add(1002, "OPS-014", "Rahul Menon", "Operations", "Onboarding");
        table.Rows.Add(1003, "HR-022", "Meera Shah", "Human Resources", "Active");

        return table;
    }
}
