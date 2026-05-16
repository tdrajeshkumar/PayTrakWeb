using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Repositories;

public class ComponentMasterRepository : IComponentMasterRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ComponentMasterRepository> _logger;
    private bool? _hasIsDeletedColumn;

    public ComponentMasterRepository(
        IConfiguration configuration,
        ILogger<ComponentMasterRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<List<ComponentGridRowModel>> GetAllAsync()
    {
        try
        {
            var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
            var sql = $"""
                SELECT
                    CM.Id,
                    CM.Name,
                    CM.ShortName,
                    ISNULL(CM.GLCode, '') AS GLCode,
                    ISNULL(CM.ProRata, 0) AS ProRata,
                    ISNULL(CM.Arrears, 0) AS Arrears,
                    ISNULL(CM.Formula, '') AS Formula,
                    ISNULL(CM.ListValues, '') AS ListValues,
                    CM.SequenceOrder,
                    ISNULL(CM.ShowInPayReg, 0) AS ShowInPayReg,
                    ISNULL(CM.Abstract_CTC, 0) AS Abstract_CTC,
                    ISNULL(CM.ESI, 0) AS ESI,
                    ISNULL(CM.RoundOffTo, '') AS RoundOffTo,
                    CM.RoundOffValue,
                    ISNULL(CM.CarryForward, 0) AS CarryForward,
                    ISNULL(CM.ShowInPaySlip, 0) AS ShowInPaySlip,
                    ISNULL(CM.AffectedByUnpaid, 0) AS AffectedByUnpaid,
                    ISNULL(CM.AffectedByHalfPaid, 0) AS AffectedByHalfPaid,
                    ISNULL(CM.AffectedByQtrPaid, 0) AS AffectedByQtrPaid,
                    ISNULL(CM.TakenForEncash, 0) AS TakenForEncash,
                    ISNULL(CM.ChkImport, 0) AS ChkImport,
                    ISNULL(CM.IsFormulaMultiPayGroup, 0) AS IsFormulaMultiPayGroup,
                    ISNULL(CT.Name, '') AS ComponentType
                FROM dbo.ComponentMaster CM
                LEFT JOIN dbo.ComponentTypeMaster CT
                    ON CM.ComponentTypeId = CT.Id
                {(hasIsDeletedColumn ? "WHERE ISNULL(CM.IsDeleted, 0) = 0" : string.Empty)}
                ORDER BY CM.Name
                """;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            var result = new List<ComponentGridRowModel>();
            while (await reader.ReadAsync())
            {
                result.Add(new ComponentGridRowModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                    GLCode = reader["GLCode"]?.ToString() ?? string.Empty,
                    ProRata = reader["ProRata"] != DBNull.Value && Convert.ToBoolean(reader["ProRata"]),
                    Arrears = reader["Arrears"] != DBNull.Value && Convert.ToBoolean(reader["Arrears"]),
                    Formula = reader["Formula"]?.ToString() ?? string.Empty,
                    ListValues = reader["ListValues"]?.ToString() ?? string.Empty,
                    SequenceOrder = reader["SequenceOrder"] == DBNull.Value ? null : Convert.ToDecimal(reader["SequenceOrder"]),
                    ShowInPayReg = reader["ShowInPayReg"] != DBNull.Value && Convert.ToBoolean(reader["ShowInPayReg"]),
                    AbstractCtc = reader["Abstract_CTC"] != DBNull.Value && Convert.ToBoolean(reader["Abstract_CTC"]),
                    Esi = reader["ESI"] != DBNull.Value && Convert.ToBoolean(reader["ESI"]),
                    RoundOffTo = reader["RoundOffTo"]?.ToString() ?? string.Empty,
                    RoundOffValue = reader["RoundOffValue"] == DBNull.Value ? null : Convert.ToByte(reader["RoundOffValue"]),
                    CarryForward = reader["CarryForward"] != DBNull.Value && Convert.ToBoolean(reader["CarryForward"]),
                    ShowInPaySlip = reader["ShowInPaySlip"] != DBNull.Value && Convert.ToBoolean(reader["ShowInPaySlip"]),
                    AffectedByUnpaid = reader["AffectedByUnpaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByUnpaid"]),
                    AffectedByHalfPaid = reader["AffectedByHalfPaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByHalfPaid"]),
                    AffectedByQtrPaid = reader["AffectedByQtrPaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByQtrPaid"]),
                    TakenForEncash = reader["TakenForEncash"] != DBNull.Value && Convert.ToBoolean(reader["TakenForEncash"]),
                    ChkImport = reader["ChkImport"] != DBNull.Value && Convert.ToBoolean(reader["ChkImport"]),
                    IsFormulaMultiPayGroup = reader["IsFormulaMultiPayGroup"] != DBNull.Value && Convert.ToBoolean(reader["IsFormulaMultiPayGroup"]),
                    ComponentType = reader["ComponentType"]?.ToString() ?? string.Empty
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while fetching all Component Master records");
            throw;
        }
    }

    public async Task<List<ComponentGridRowModel>> SearchAsync(string search)
    {
        try
        {
            var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
            var sql = $"""
                SELECT
                    CM.Id,
                    CM.Name,
                    CM.ShortName,
                    ISNULL(CM.GLCode, '') AS GLCode,
                    ISNULL(CM.ProRata, 0) AS ProRata,
                    ISNULL(CM.Arrears, 0) AS Arrears,
                    ISNULL(CM.Formula, '') AS Formula,
                    ISNULL(CM.ListValues, '') AS ListValues,
                    CM.SequenceOrder,
                    ISNULL(CM.ShowInPayReg, 0) AS ShowInPayReg,
                    ISNULL(CM.Abstract_CTC, 0) AS Abstract_CTC,
                    ISNULL(CM.ESI, 0) AS ESI,
                    ISNULL(CM.RoundOffTo, '') AS RoundOffTo,
                    CM.RoundOffValue,
                    ISNULL(CM.CarryForward, 0) AS CarryForward,
                    ISNULL(CM.ShowInPaySlip, 0) AS ShowInPaySlip,
                    ISNULL(CM.AffectedByUnpaid, 0) AS AffectedByUnpaid,
                    ISNULL(CM.AffectedByHalfPaid, 0) AS AffectedByHalfPaid,
                    ISNULL(CM.AffectedByQtrPaid, 0) AS AffectedByQtrPaid,
                    ISNULL(CM.TakenForEncash, 0) AS TakenForEncash,
                    ISNULL(CM.ChkImport, 0) AS ChkImport,
                    ISNULL(CM.IsFormulaMultiPayGroup, 0) AS IsFormulaMultiPayGroup,
                    ISNULL(CT.Name, '') AS ComponentType
                FROM dbo.ComponentMaster CM
                LEFT JOIN dbo.ComponentTypeMaster CT
                    ON CM.ComponentTypeId = CT.Id
                WHERE (
                        CM.Name LIKE @Search
                        OR CM.ShortName LIKE @Search
                      )
                  {(hasIsDeletedColumn ? "AND ISNULL(CM.IsDeleted, 0) = 0" : string.Empty)}
                ORDER BY CM.Name
                """;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add(CreateParameter("@Search", SqlDbType.VarChar, $"%{search}%"));

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            var result = new List<ComponentGridRowModel>();
            while (await reader.ReadAsync())
            {
                result.Add(new ComponentGridRowModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
                    GLCode = reader["GLCode"]?.ToString() ?? string.Empty,
                    ProRata = reader["ProRata"] != DBNull.Value && Convert.ToBoolean(reader["ProRata"]),
                    Arrears = reader["Arrears"] != DBNull.Value && Convert.ToBoolean(reader["Arrears"]),
                    Formula = reader["Formula"]?.ToString() ?? string.Empty,
                    ListValues = reader["ListValues"]?.ToString() ?? string.Empty,
                    SequenceOrder = reader["SequenceOrder"] == DBNull.Value ? null : Convert.ToDecimal(reader["SequenceOrder"]),
                    ShowInPayReg = reader["ShowInPayReg"] != DBNull.Value && Convert.ToBoolean(reader["ShowInPayReg"]),
                    AbstractCtc = reader["Abstract_CTC"] != DBNull.Value && Convert.ToBoolean(reader["Abstract_CTC"]),
                    Esi = reader["ESI"] != DBNull.Value && Convert.ToBoolean(reader["ESI"]),
                    RoundOffTo = reader["RoundOffTo"]?.ToString() ?? string.Empty,
                    RoundOffValue = reader["RoundOffValue"] == DBNull.Value ? null : Convert.ToByte(reader["RoundOffValue"]),
                    CarryForward = reader["CarryForward"] != DBNull.Value && Convert.ToBoolean(reader["CarryForward"]),
                    ShowInPaySlip = reader["ShowInPaySlip"] != DBNull.Value && Convert.ToBoolean(reader["ShowInPaySlip"]),
                    AffectedByUnpaid = reader["AffectedByUnpaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByUnpaid"]),
                    AffectedByHalfPaid = reader["AffectedByHalfPaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByHalfPaid"]),
                    AffectedByQtrPaid = reader["AffectedByQtrPaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByQtrPaid"]),
                    TakenForEncash = reader["TakenForEncash"] != DBNull.Value && Convert.ToBoolean(reader["TakenForEncash"]),
                    ChkImport = reader["ChkImport"] != DBNull.Value && Convert.ToBoolean(reader["ChkImport"]),
                    IsFormulaMultiPayGroup = reader["IsFormulaMultiPayGroup"] != DBNull.Value && Convert.ToBoolean(reader["IsFormulaMultiPayGroup"]),
                    ComponentType = reader["ComponentType"]?.ToString() ?? string.Empty
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while searching Component Master records");
            throw;
        }
    }

    public async Task<ComponentMasterModel?> GetByIdAsync(int id)
    {
        try
        {
            var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
            var sql = $"""
                SELECT
                    Id,
                    Name,
                    ShortName,
                    GLCode,
                    ProRata,
                    Arrears,
                    ComponentTypeId,
                    DataTypeId,
                    CalculationTypeId,
                    Formula,
                    ListValues,
                    SequenceOrder,
                    ShowInPayReg,
                    Abstract_CTC,
                    ESI,
                    RoundOffTo,
                    RoundOffValue,
                    CarryForward,
                    ShowInPaySlip,
                    AffectedByUnpaid,
                    AffectedByHalfPaid,
                    AffectedByQtrPaid,
                    TakenForEncash,
                    ChkImport,
                    IsFormulaMultiPayGroup,
                    {(hasIsDeletedColumn ? "IsDeleted" : "CAST(0 AS bit) AS IsDeleted")}
                FROM dbo.ComponentMaster
                WHERE Id = @Id
                  {(hasIsDeletedColumn ? "AND ISNULL(IsDeleted, 0) = 0" : string.Empty)}
                """;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add(CreateParameter("@Id", SqlDbType.Int, id));

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            var model = MapRecord(reader);
            model.PayGroupIds = (await GetPayGroupsAsync(model.Id))
                .Where(x => x.Selected)
                .Select(x => x.Id)
                .ToList();

            return model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading Component Master {ComponentId}", id);
            throw;
        }
    }

    public async Task<int> InsertAsync(ComponentMasterModel model)
    {
        try
        {
            var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
            var sql = $"""
                INSERT INTO dbo.ComponentMaster
                (
                    Name,
                    ShortName,
                    GLCode,
                    ProRata,
                    Arrears,
                    ComponentTypeId,
                    DataTypeId,
                    CalculationTypeId,
                    Formula,
                    ListValues,
                    SequenceOrder,
                    ShowInPayReg,
                    Abstract_CTC,
                    ESI,
                    RoundOffTo,
                    RoundOffValue,
                    CarryForward,
                    ShowInPaySlip,
                    AffectedByUnpaid,
                    AffectedByHalfPaid,
                    AffectedByQtrPaid,
                    TakenForEncash,
                    ChkImport,
                    IsFormulaMultiPayGroup,
                    CreatedOn,
                    CreatedBy
                    {(hasIsDeletedColumn ? ", IsDeleted" : string.Empty)}
                )
                VALUES
                (
                    @Name,
                    @ShortName,
                    @GLCode,
                    @ProRata,
                    @Arrears,
                    @ComponentTypeId,
                    @DataTypeId,
                    @CalculationTypeId,
                    @Formula,
                    @ListValues,
                    @SequenceOrder,
                    @ShowInPayReg,
                    @Abstract_CTC,
                    @ESI,
                    @RoundOffTo,
                    @RoundOffValue,
                    @CarryForward,
                    @ShowInPaySlip,
                    @AffectedByUnpaid,
                    @AffectedByHalfPaid,
                    @AffectedByQtrPaid,
                    @TakenForEncash,
                    @ChkImport,
                    @IsFormulaMultiPayGroup,
                    @CreatedOn,
                    @CreatedBy
                    {(hasIsDeletedColumn ? ", 0" : string.Empty)}
                );

                SELECT CAST(SCOPE_IDENTITY() AS int);
                """;

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();
            using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            AddSaveParameters(command, model);

            try
            {
                var newId = Convert.ToInt32(await command.ExecuteScalarAsync());
                await SaveMappingsAsync(connection, (SqlTransaction)transaction, newId, model.PayGroupIds);
                await transaction.CommitAsync();
                return newId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while inserting Component Master {ShortName}", model.ShortName);
            throw;
        }
    }

    public async Task<int> UpdateAsync(ComponentMasterModel model)
    {
        try
        {
            var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
            var sql = $"""
                UPDATE dbo.ComponentMaster
                SET
                    Name = @Name,
                    GLCode = @GLCode,
                    ProRata = @ProRata,
                    Arrears = @Arrears,
                    ComponentTypeId = @ComponentTypeId,
                    DataTypeId = @DataTypeId,
                    CalculationTypeId = @CalculationTypeId,
                    Formula = @Formula,
                    ListValues = @ListValues,
                    SequenceOrder = @SequenceOrder,
                    ShowInPayReg = @ShowInPayReg,
                    Abstract_CTC = @Abstract_CTC,
                    ESI = @ESI,
                    RoundOffTo = @RoundOffTo,
                    RoundOffValue = @RoundOffValue,
                    CarryForward = @CarryForward,
                    ShowInPaySlip = @ShowInPaySlip,
                    AffectedByUnpaid = @AffectedByUnpaid,
                    AffectedByHalfPaid = @AffectedByHalfPaid,
                    AffectedByQtrPaid = @AffectedByQtrPaid,
                    TakenForEncash = @TakenForEncash,
                    ChkImport = @ChkImport,
                    IsFormulaMultiPayGroup = @IsFormulaMultiPayGroup
                WHERE Id = @Id
                  {(hasIsDeletedColumn ? "AND ISNULL(IsDeleted, 0) = 0" : string.Empty)}
                """;

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();
            using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            AddSaveParameters(command, model);
            command.Parameters.Add(CreateParameter("@Id", SqlDbType.Int, model.Id));

            try
            {
                var affected = await command.ExecuteNonQueryAsync();
                await SaveMappingsAsync(connection, (SqlTransaction)transaction, model.Id, model.PayGroupIds);
                await transaction.CommitAsync();
                return affected;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating Component Master {ComponentId}", model.Id);
            throw;
        }
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        try
        {
            var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
            if (!hasIsDeletedColumn)
            {
                throw new InvalidOperationException("Soft delete requires dbo.ComponentMaster.IsDeleted column.");
            }

            const string sql = """
                UPDATE dbo.ComponentMaster
                SET IsDeleted = 1
                WHERE Id = @Id
                  AND ISNULL(IsDeleted, 0) = 0
                """;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add(CreateParameter("@Id", SqlDbType.Int, id));

            await connection.OpenAsync();
            var affected = await command.ExecuteNonQueryAsync();
            return affected > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting Component Master {ComponentId}", id);
            throw;
        }
    }

    public async Task<bool> ExistsByNameAsync(string name, int excludeId)
    {
        try
        {
            return await ExistsAsync("Name", name, excludeId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while checking Component Master duplicate name");
            throw;
        }
    }

    public async Task<bool> ExistsByShortNameAsync(string shortName, int excludeId)
    {
        try
        {
            return await ExistsAsync("ShortName", shortName, excludeId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while checking Component Master duplicate short name");
            throw;
        }
    }

    public async Task<List<PayGroupSelectionModel>> GetPayGroupsAsync(int componentId)
    {
        try
        {
            const string sql = """
                SELECT
                    PGM.Id,
                    PGM.Name,
                    CASE WHEN PGD.ComponentId IS NULL THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS Selected
                FROM dbo.PayGroupMaster PGM
                LEFT JOIN dbo.PayGroupDetails PGD
                    ON PGM.Id = PGD.PayGroupId
                   AND PGD.ComponentId = @ComponentId
                ORDER BY PGM.Name
                """;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add(CreateParameter("@ComponentId", SqlDbType.Int, componentId));

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            var result = new List<PayGroupSelectionModel>();
            while (await reader.ReadAsync())
            {
                result.Add(new PayGroupSelectionModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader["Name"]?.ToString() ?? string.Empty,
                    Selected = reader["Selected"] != DBNull.Value && Convert.ToBoolean(reader["Selected"])
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading pay groups for Component Master {ComponentId}", componentId);
            throw;
        }
    }

    public Task<IReadOnlyList<LookupItemModel>> GetComponentTypesAsync()
    {
        return GetLookupAsync("dbo.ComponentTypeMaster");
    }

    public Task<IReadOnlyList<LookupItemModel>> GetDataTypesAsync()
    {
        return GetLookupAsync("dbo.DataTypeMaster");
    }

    public Task<IReadOnlyList<LookupItemModel>> GetCalculationTypesAsync()
    {
        return GetLookupAsync("dbo.CalculationTypeMaster");
    }

    private async Task<IReadOnlyList<LookupItemModel>> GetLookupAsync(string tableName)
    {
        try
        {
            var sql = $"""
                SELECT Id, Name
                FROM {tableName}
                ORDER BY Id
                """;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            var result = new List<LookupItemModel>();
            while (await reader.ReadAsync())
            {
                result.Add(new LookupItemModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader["Name"]?.ToString() ?? string.Empty
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading lookup data from {TableName}", tableName);
            throw;
        }
    }

    private async Task<bool> ExistsAsync(string columnName, string value, int excludeId)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            SELECT COUNT(1)
            FROM dbo.ComponentMaster
            WHERE {columnName} = @Value
              AND Id <> @Id
              {(hasIsDeletedColumn ? "AND ISNULL(IsDeleted, 0) = 0" : string.Empty)}
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(CreateParameter("@Value", SqlDbType.VarChar, value));
        command.Parameters.Add(CreateParameter("@Id", SqlDbType.Int, excludeId));

        await connection.OpenAsync();
        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    private async Task SaveMappingsAsync(SqlConnection connection, SqlTransaction transaction, int componentId, IEnumerable<int> payGroupIds)
    {
        const string deleteSql = """
            DELETE FROM dbo.PayGroupDetails
            WHERE ComponentId = @ComponentId
            """;

        using (var deleteCommand = new SqlCommand(deleteSql, connection, transaction))
        {
            deleteCommand.Parameters.Add(CreateParameter("@ComponentId", SqlDbType.Int, componentId));
            await deleteCommand.ExecuteNonQueryAsync();
        }

        const string insertSql = """
            INSERT INTO dbo.PayGroupDetails
            (
                PayGroupId,
                ComponentId
            )
            VALUES
            (
                @PayGroupId,
                @ComponentId
            )
            """;

        foreach (var payGroupId in payGroupIds.Distinct().Where(id => id > 0))
        {
            using var insertCommand = new SqlCommand(insertSql, connection, transaction);
            insertCommand.Parameters.Add(CreateParameter("@PayGroupId", SqlDbType.Int, payGroupId));
            insertCommand.Parameters.Add(CreateParameter("@ComponentId", SqlDbType.Int, componentId));
            await insertCommand.ExecuteNonQueryAsync();
        }
    }

    private static ComponentMasterModel MapRecord(SqlDataReader reader)
    {
        return new ComponentMasterModel
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader["Name"]?.ToString() ?? string.Empty,
            ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
            GLCode = reader["GLCode"]?.ToString() ?? string.Empty,
            ProRata = reader["ProRata"] != DBNull.Value && Convert.ToBoolean(reader["ProRata"]),
            Arrears = reader["Arrears"] != DBNull.Value && Convert.ToBoolean(reader["Arrears"]),
            ComponentTypeId = reader["ComponentTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ComponentTypeId"]),
            DataTypeId = reader["DataTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DataTypeId"]),
            CalculationTypeId = reader["CalculationTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CalculationTypeId"]),
            Formula = reader["Formula"]?.ToString() ?? string.Empty,
            ListValues = reader["ListValues"]?.ToString() ?? string.Empty,
            SequenceOrder = reader["SequenceOrder"] == DBNull.Value ? null : Convert.ToDecimal(reader["SequenceOrder"]),
            ShowInPayReg = reader["ShowInPayReg"] != DBNull.Value && Convert.ToBoolean(reader["ShowInPayReg"]),
            AbstractCtc = reader["Abstract_CTC"] != DBNull.Value && Convert.ToBoolean(reader["Abstract_CTC"]),
            Esi = reader["ESI"] != DBNull.Value && Convert.ToBoolean(reader["ESI"]),
            RoundOffTo = reader["RoundOffTo"]?.ToString() ?? string.Empty,
            RoundOffValue = reader["RoundOffValue"] == DBNull.Value ? null : Convert.ToByte(reader["RoundOffValue"]),
            CarryForward = reader["CarryForward"] != DBNull.Value && Convert.ToBoolean(reader["CarryForward"]),
            ShowInPaySlip = reader["ShowInPaySlip"] != DBNull.Value && Convert.ToBoolean(reader["ShowInPaySlip"]),
            AffectedByUnpaid = reader["AffectedByUnpaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByUnpaid"]),
            AffectedByHalfPaid = reader["AffectedByHalfPaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByHalfPaid"]),
            AffectedByQtrPaid = reader["AffectedByQtrPaid"] != DBNull.Value && Convert.ToBoolean(reader["AffectedByQtrPaid"]),
            TakenForEncash = reader["TakenForEncash"] != DBNull.Value && Convert.ToBoolean(reader["TakenForEncash"]),
            ChkImport = reader["ChkImport"] != DBNull.Value && Convert.ToBoolean(reader["ChkImport"]),
            IsFormulaMultiPayGroup = reader["IsFormulaMultiPayGroup"] != DBNull.Value && Convert.ToBoolean(reader["IsFormulaMultiPayGroup"]),
            IsDeleted = reader["IsDeleted"] != DBNull.Value && Convert.ToBoolean(reader["IsDeleted"])
        };
    }

    private static void AddSaveParameters(SqlCommand command, ComponentMasterModel model)
    {
        command.Parameters.Add(CreateParameter("@Name", SqlDbType.VarChar, model.Name));
        command.Parameters.Add(CreateParameter("@ShortName", SqlDbType.VarChar, model.ShortName));
        command.Parameters.Add(CreateNullableParameter("@GLCode", SqlDbType.VarChar, model.GLCode));
        command.Parameters.Add(CreateParameter("@ProRata", SqlDbType.Bit, model.ProRata));
        command.Parameters.Add(CreateParameter("@Arrears", SqlDbType.Bit, model.Arrears));
        command.Parameters.Add(CreateParameter("@ComponentTypeId", SqlDbType.Int, model.ComponentTypeId));
        command.Parameters.Add(CreateParameter("@DataTypeId", SqlDbType.Int, model.DataTypeId));
        command.Parameters.Add(CreateParameter("@CalculationTypeId", SqlDbType.Int, model.CalculationTypeId));
        command.Parameters.Add(CreateNullableParameter("@Formula", SqlDbType.VarChar, model.Formula));
        command.Parameters.Add(CreateNullableParameter("@ListValues", SqlDbType.VarChar, model.ListValues));
        command.Parameters.Add(CreateNullableParameter("@SequenceOrder", SqlDbType.Decimal, model.SequenceOrder));
        command.Parameters.Add(CreateParameter("@ShowInPayReg", SqlDbType.Bit, model.ShowInPayReg));
        command.Parameters.Add(CreateParameter("@Abstract_CTC", SqlDbType.Bit, model.AbstractCtc));
        command.Parameters.Add(CreateParameter("@ESI", SqlDbType.Bit, model.Esi));
        command.Parameters.Add(CreateNullableParameter("@RoundOffTo", SqlDbType.VarChar, model.RoundOffTo));
        command.Parameters.Add(CreateNullableParameter("@RoundOffValue", SqlDbType.TinyInt, model.RoundOffValue));
        command.Parameters.Add(CreateParameter("@CarryForward", SqlDbType.Bit, model.CarryForward));
        command.Parameters.Add(CreateParameter("@ShowInPaySlip", SqlDbType.Bit, model.ShowInPaySlip));
        command.Parameters.Add(CreateParameter("@AffectedByUnpaid", SqlDbType.Bit, model.AffectedByUnpaid));
        command.Parameters.Add(CreateParameter("@AffectedByHalfPaid", SqlDbType.Bit, model.AffectedByHalfPaid));
        command.Parameters.Add(CreateParameter("@AffectedByQtrPaid", SqlDbType.Bit, model.AffectedByQtrPaid));
        command.Parameters.Add(CreateParameter("@TakenForEncash", SqlDbType.Bit, model.TakenForEncash));
        command.Parameters.Add(CreateParameter("@ChkImport", SqlDbType.Bit, model.ChkImport));
        command.Parameters.Add(CreateParameter("@IsFormulaMultiPayGroup", SqlDbType.Bit, model.IsFormulaMultiPayGroup));
        command.Parameters.Add(CreateParameter("@CreatedOn", SqlDbType.DateTime, DateTime.Now));
        command.Parameters.Add(CreateParameter("@CreatedBy", SqlDbType.VarChar, "ADMIN"));
    }

    private static SqlParameter CreateParameter(string name, SqlDbType type, object value)
    {
        return new SqlParameter(name, type)
        {
            Value = value
        };
    }

    private static SqlParameter CreateNullableParameter(string name, SqlDbType type, object? value)
    {
        var parameter = new SqlParameter(name, type)
        {
            Value = value switch
            {
                string text when string.IsNullOrWhiteSpace(text) => DBNull.Value,
                null => DBNull.Value,
                _ => value
            }
        };

        if (type == SqlDbType.Decimal)
        {
            parameter.Precision = 18;
            parameter.Scale = 3;
        }

        return parameter;
    }

    private async Task<bool> HasIsDeletedColumnAsync()
    {
        if (_hasIsDeletedColumn.HasValue)
        {
            return _hasIsDeletedColumn.Value;
        }

        const string sql = """
            SELECT CASE
                WHEN COL_LENGTH('dbo.ComponentMaster', 'IsDeleted') IS NULL THEN 0
                ELSE 1
            END
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        _hasIsDeletedColumn = Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
        return _hasIsDeletedColumn.Value;
    }
}
