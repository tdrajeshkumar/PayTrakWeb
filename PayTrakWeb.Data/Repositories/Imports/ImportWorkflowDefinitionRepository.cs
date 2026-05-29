using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Repositories.Imports;

public sealed class ImportWorkflowDefinitionRepository : IImportWorkflowDefinitionRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ImportWorkflowDefinitionRepository> _logger;

    public ImportWorkflowDefinitionRepository(IConfiguration configuration, ILogger<ImportWorkflowDefinitionRepository> logger)
    {
        _logger = logger;
        _connectionString = ResolveConnectionString(configuration);
    }

    public async Task<IReadOnlyList<ImportWorkflowDefinitionRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           select Id, SheetName, WorkflowName, ValidationProfile, CommitStrategy, IsEnabled, ModifiedBy, ModifiedOnUtc
                           from dbo.ImportWorkflowDefinition;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            var result = new List<ImportWorkflowDefinitionRecord>();
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result.Add(new ImportWorkflowDefinitionRecord
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    SheetName = reader["SheetName"]?.ToString() ?? string.Empty,
                    WorkflowName = reader["WorkflowName"]?.ToString() ?? string.Empty,
                    ValidationProfile = reader["ValidationProfile"]?.ToString() ?? string.Empty,
                    CommitStrategy = reader["CommitStrategy"]?.ToString() ?? string.Empty,
                    IsEnabled = reader["IsEnabled"] != DBNull.Value && Convert.ToBoolean(reader["IsEnabled"]),
                    ModifiedBy = reader["ModifiedBy"]?.ToString() ?? string.Empty,
                    ModifiedOnUtc = reader["ModifiedOnUtc"] == DBNull.Value
                        ? DateTime.MinValue
                        : Convert.ToDateTime(reader["ModifiedOnUtc"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import workflow definition load failed.");
            throw new DataAccessException("Unable to load import workflow definitions.", ex);
        }
    }

    public async Task<string?> GetLastWorkbookPathAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           declare @lastWorkbookPath nvarchar(1000);

                           select top (1) @lastWorkbookPath = LastWorkbookPath
                           from dbo.ImportWorkflowRegistryState;

                           if (@lastWorkbookPath is null or ltrim(rtrim(@lastWorkbookPath)) = '')
                              and object_id('dbo.ImportMapping', 'U') is not null
                           begin
                               select top (1) @lastWorkbookPath = ExcelPath
                               from dbo.ImportMapping
                               where ExcelPath is not null
                                 and ltrim(rtrim(ExcelPath)) <> ''
                               order by ScreenName;
                           end;

                           select @lastWorkbookPath;
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
            return result?.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import workflow registry state load failed.");
            throw new DataAccessException("Unable to load import workbook path.", ex);
        }
    }

    public async Task SaveLastWorkbookPathAsync(string workbookPath, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           merge dbo.ImportWorkflowRegistryState as target
                           using (select cast(1 as int) as Id, @LastWorkbookPath as LastWorkbookPath) as source
                           on target.Id = source.Id
                           when matched then
                               update set LastWorkbookPath = source.LastWorkbookPath
                           when not matched then
                               insert (Id, LastWorkbookPath)
                               values (source.Id, source.LastWorkbookPath);
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@LastWorkbookPath", workbookPath);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import workflow registry state save failed.");
            throw new DataAccessException("Unable to save import workbook path.", ex);
        }
    }

    public async Task UpsertAsync(IReadOnlyCollection<ImportWorkflowDefinitionRecord> definitions, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           merge dbo.ImportWorkflowDefinition as target
                           using
                           (
                               select @Id as Id,
                                      @SheetName as SheetName,
                                      @WorkflowName as WorkflowName,
                                      @ValidationProfile as ValidationProfile,
                                      @CommitStrategy as CommitStrategy,
                                      @IsEnabled as IsEnabled,
                                      @ModifiedBy as ModifiedBy,
                                      @ModifiedOnUtc as ModifiedOnUtc
                           ) as source
                           on target.WorkflowName = source.WorkflowName
                           when matched then
                               update
                               set SheetName = source.SheetName,
                                   ValidationProfile = source.ValidationProfile,
                                   CommitStrategy = source.CommitStrategy,
                                   IsEnabled = source.IsEnabled,
                                   ModifiedBy = source.ModifiedBy,
                                   ModifiedOnUtc = source.ModifiedOnUtc
                           when not matched then
                               insert (Id, SheetName, WorkflowName, ValidationProfile, CommitStrategy, IsEnabled, ModifiedBy, ModifiedOnUtc)
                               values (source.Id, source.SheetName, source.WorkflowName, source.ValidationProfile, source.CommitStrategy, source.IsEnabled, source.ModifiedBy, source.ModifiedOnUtc);
                           """;

        try
        {
            await EnsureTableAsync(cancellationToken).ConfigureAwait(false);
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            foreach (var definition in definitions)
            {
                await using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", definition.Id);
                command.Parameters.AddWithValue("@SheetName", definition.SheetName);
                command.Parameters.AddWithValue("@WorkflowName", definition.WorkflowName);
                command.Parameters.AddWithValue("@ValidationProfile", definition.ValidationProfile);
                command.Parameters.AddWithValue("@CommitStrategy", definition.CommitStrategy);
                command.Parameters.AddWithValue("@IsEnabled", definition.IsEnabled);
                command.Parameters.AddWithValue("@ModifiedBy", definition.ModifiedBy);
                command.Parameters.AddWithValue("@ModifiedOnUtc", definition.ModifiedOnUtc);
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import workflow definition save failed.");
            throw new DataAccessException("Unable to save import workflow definitions.", ex);
        }
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           if object_id('dbo.ImportWorkflowDefinition', 'U') is null
                           begin
                               create table dbo.ImportWorkflowDefinition
                               (
                                   Id uniqueidentifier not null primary key,
                                   SheetName nvarchar(200) not null,
                                   WorkflowName nvarchar(200) not null,
                                   ValidationProfile nvarchar(200) not null,
                                   CommitStrategy nvarchar(200) not null,
                                   IsEnabled bit not null constraint DF_ImportWorkflowDefinition_IsEnabled default(1),
                                   ModifiedBy nvarchar(100) not null,
                                   ModifiedOnUtc datetime2 not null
                               );

                               create unique index UX_ImportWorkflowDefinition_SheetName
                                   on dbo.ImportWorkflowDefinition(SheetName);

                               create unique index UX_ImportWorkflowDefinition_WorkflowName
                                   on dbo.ImportWorkflowDefinition(WorkflowName);
                           end;

                           if object_id('dbo.ImportWorkflowRegistryState', 'U') is null
                           begin
                               create table dbo.ImportWorkflowRegistryState
                               (
                                   Id int not null primary key,
                                   LastWorkbookPath nvarchar(1000) null
                               );
                           end;

                           if not exists
                           (
                               select 1
                               from sys.indexes
                               where name = 'UX_ImportWorkflowDefinition_WorkflowName'
                                 and object_id = object_id('dbo.ImportWorkflowDefinition')
                           )
                           begin
                               create unique index UX_ImportWorkflowDefinition_WorkflowName
                                   on dbo.ImportWorkflowDefinition(WorkflowName);
                           end;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private string ResolveConnectionString(IConfiguration configuration)
    {
        var configured = configuration.GetConnectionString("DefaultConnection")
                         ?? configuration["ConnectionStrings:DefaultConnection"];

        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var fallbackConfiguration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        configured = fallbackConfiguration.GetConnectionString("DefaultConnection")
                     ?? fallbackConfiguration["ConnectionStrings:DefaultConnection"];

        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        throw new DataAccessException("DefaultConnection is not configured for import workflow definitions.");
    }
}
