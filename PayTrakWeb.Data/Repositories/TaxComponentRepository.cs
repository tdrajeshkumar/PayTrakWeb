using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Repositories;

public class TaxComponentRepository : ITaxComponentRepository
{
    private readonly string _connectionString;
    private bool? _hasIsDeletedColumn;

    public TaxComponentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
    }

    public async Task<List<TaxComponentModel>> GetAllAsync()
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            SELECT
                Id,
                Name,
                ShortName,
                ComponentType,
                ComponentValue,
                EntryType,
                SeqOrder,
                ShowInTaxReg,
                CreatedOn,
                CreatedBy,
                Formula,
                NDeclarationId,
                IsFormulaReq,
                CalculationSequenceOrder,
                RoundOffTo,
                RoundOffValue,
                TaxAdjustmentChk,
                {(hasIsDeletedColumn ? "IsDeleted" : "CAST(0 AS bit) AS IsDeleted")}
            FROM dbo.TaxComponentMaster
            {(hasIsDeletedColumn ? "WHERE IsDeleted = 0" : string.Empty)}
            ORDER BY Name
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        var result = new List<TaxComponentModel>();
        while (await reader.ReadAsync())
        {
            result.Add(MapRecord(reader));
        }

        return result;
    }

    public async Task<List<TaxComponentModel>> SearchAsync(string search)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            SELECT
                Id,
                Name,
                ShortName,
                ComponentType,
                ComponentValue,
                EntryType,
                SeqOrder,
                ShowInTaxReg,
                CreatedOn,
                CreatedBy,
                Formula,
                NDeclarationId,
                IsFormulaReq,
                CalculationSequenceOrder,
                RoundOffTo,
                RoundOffValue,
                TaxAdjustmentChk,
                {(hasIsDeletedColumn ? "IsDeleted" : "CAST(0 AS bit) AS IsDeleted")}
            FROM dbo.TaxComponentMaster
            WHERE (
                    ShortName LIKE @Search
                    OR Name LIKE @Search
              )
              {(hasIsDeletedColumn ? "AND IsDeleted = 0" : string.Empty)}
            ORDER BY Name
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(CreateParameter("@Search", SqlDbType.VarChar, $"{search}%"));

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        var result = new List<TaxComponentModel>();
        while (await reader.ReadAsync())
        {
            result.Add(MapRecord(reader));
        }

        return result;
    }

    public async Task<TaxComponentModel?> GetByIdAsync(int id)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            SELECT
                Id,
                Name,
                ShortName,
                ComponentType,
                ComponentValue,
                EntryType,
                SeqOrder,
                ShowInTaxReg,
                CreatedOn,
                CreatedBy,
                Formula,
                NDeclarationId,
                IsFormulaReq,
                CalculationSequenceOrder,
                RoundOffTo,
                RoundOffValue,
                TaxAdjustmentChk,
                {(hasIsDeletedColumn ? "IsDeleted" : "CAST(0 AS bit) AS IsDeleted")}
            FROM dbo.TaxComponentMaster
            WHERE Id = @Id
              {(hasIsDeletedColumn ? "AND IsDeleted = 0" : string.Empty)}
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(CreateParameter("@Id", SqlDbType.Int, id));

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapRecord(reader);
        }

        return null;
    }

    public async Task<int> InsertAsync(TaxComponentModel model)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            INSERT INTO dbo.TaxComponentMaster
            (
                Name,
                ShortName,
                ComponentType,
                ComponentValue,
                EntryType,
                SeqOrder,
                ShowInTaxReg,
                CreatedOn,
                CreatedBy,
                Formula,
                NDeclarationId,
                IsFormulaReq,
                CalculationSequenceOrder,
                RoundOffTo,
                RoundOffValue,
                TaxAdjustmentChk{(hasIsDeletedColumn ? "," : string.Empty)}
                {(hasIsDeletedColumn ? "IsDeleted" : string.Empty)}
            )
            VALUES
            (
                @Name,
                @ShortName,
                @ComponentType,
                @ComponentValue,
                @EntryType,
                @SeqOrder,
                @ShowInTaxReg,
                @CreatedOn,
                @CreatedBy,
                @Formula,
                @NDeclarationId,
                @IsFormulaReq,
                @CalculationSequenceOrder,
                @RoundOffTo,
                @RoundOffValue,
                @TaxAdjustmentChk{(hasIsDeletedColumn ? "," : string.Empty)}
                {(hasIsDeletedColumn ? "0" : string.Empty)}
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
            await transaction.CommitAsync();
            return newId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<int> UpdateAsync(TaxComponentModel model)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            UPDATE dbo.TaxComponentMaster
            SET
                Name = @Name,
                ComponentType = @ComponentType,
                ComponentValue = @ComponentValue,
                EntryType = @EntryType,
                SeqOrder = @SeqOrder,
                ShowInTaxReg = @ShowInTaxReg,
                Formula = @Formula,
                NDeclarationId = @NDeclarationId,
                IsFormulaReq = @IsFormulaReq,
                CalculationSequenceOrder = @CalculationSequenceOrder,
                RoundOffTo = @RoundOffTo,
                RoundOffValue = @RoundOffValue,
                TaxAdjustmentChk = @TaxAdjustmentChk
            WHERE Id = @Id
              {(hasIsDeletedColumn ? "AND IsDeleted = 0" : string.Empty)}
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
            await transaction.CommitAsync();
            return affected;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        if (!hasIsDeletedColumn)
        {
            throw new InvalidOperationException("Soft delete requires dbo.TaxComponentMaster.IsDeleted column.");
        }

        const string sql = """
            UPDATE dbo.TaxComponentMaster
            SET IsDeleted = 1
            WHERE Id = @Id
              AND IsDeleted = 0
            """;

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        using var transaction = await connection.BeginTransactionAsync();
        using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
        command.Parameters.Add(CreateParameter("@Id", SqlDbType.Int, id));

        try
        {
            var affected = await command.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
            return affected > 0;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ExistsByShortNameAsync(string shortName)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            SELECT COUNT(1)
            FROM dbo.TaxComponentMaster
            WHERE ShortName = @ShortName
              {(hasIsDeletedColumn ? "AND IsDeleted = 0" : string.Empty)}
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(CreateParameter("@ShortName", SqlDbType.VarChar, shortName));

        await connection.OpenAsync();
        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        var hasIsDeletedColumn = await HasIsDeletedColumnAsync();
        var sql = $"""
            SELECT COUNT(1)
            FROM dbo.TaxComponentMaster
            WHERE Name = @Name
              {(hasIsDeletedColumn ? "AND IsDeleted = 0" : string.Empty)}
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(CreateParameter("@Name", SqlDbType.VarChar, name));

        await connection.OpenAsync();
        var count = Convert.ToInt32(await command.ExecuteScalarAsync());
        return count > 0;
    }

    private static void AddSaveParameters(SqlCommand command, TaxComponentModel model)
    {
        command.Parameters.Add(CreateParameter("@Name", SqlDbType.VarChar, model.Name));
        command.Parameters.Add(CreateParameter("@ShortName", SqlDbType.VarChar, model.ShortName));
        command.Parameters.Add(CreateParameter("@ComponentType", SqlDbType.Char, model.ComponentType));
        command.Parameters.Add(CreateParameter("@ComponentValue", SqlDbType.VarChar, model.ComponentValue));
        command.Parameters.Add(CreateParameter("@EntryType", SqlDbType.VarChar, model.EntryType));
        command.Parameters.Add(CreateParameter("@SeqOrder", SqlDbType.Int, model.SeqOrder));
        command.Parameters.Add(CreateParameter("@ShowInTaxReg", SqlDbType.Bit, model.ShowInTaxReg));
        command.Parameters.Add(CreateParameter("@CreatedOn", SqlDbType.DateTime, model.CreatedOn));
        command.Parameters.Add(CreateParameter("@CreatedBy", SqlDbType.VarChar, model.CreatedBy));
        command.Parameters.Add(CreateNullableParameter("@Formula", SqlDbType.VarChar, model.Formula));
        command.Parameters.Add(CreateNullableParameter("@NDeclarationId", SqlDbType.Decimal, model.NDeclarationId));
        command.Parameters.Add(CreateParameter("@IsFormulaReq", SqlDbType.Bit, model.IsFormulaReq));
        command.Parameters.Add(CreateNullableParameter("@CalculationSequenceOrder", SqlDbType.Decimal, model.CalculationSequenceOrder));
        command.Parameters.Add(CreateNullableParameter("@RoundOffTo", SqlDbType.VarChar, model.RoundOffTo));
        command.Parameters.Add(CreateNullableParameter("@RoundOffValue", SqlDbType.TinyInt, model.RoundOffValue));
        command.Parameters.Add(CreateParameter("@TaxAdjustmentChk", SqlDbType.Bit, model.TaxAdjustmentChk));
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
        return new SqlParameter(name, type)
        {
            Value = value switch
            {
                string text when string.IsNullOrWhiteSpace(text) => DBNull.Value,
                null => DBNull.Value,
                _ => value
            }
        };
    }

    private static TaxComponentModel MapRecord(SqlDataReader reader)
    {
        return new TaxComponentModel
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader["Name"]?.ToString() ?? string.Empty,
            ShortName = reader["ShortName"]?.ToString() ?? string.Empty,
            ComponentType = reader["ComponentType"]?.ToString() ?? string.Empty,
            ComponentValue = reader["ComponentValue"]?.ToString() ?? string.Empty,
            EntryType = reader["EntryType"]?.ToString() ?? string.Empty,
            SeqOrder = reader["SeqOrder"] == DBNull.Value ? 0 : Convert.ToInt32(reader["SeqOrder"]),
            ShowInTaxReg = reader["ShowInTaxReg"] != DBNull.Value && Convert.ToBoolean(reader["ShowInTaxReg"]),
            CreatedOn = reader["CreatedOn"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CreatedOn"]),
            CreatedBy = reader["CreatedBy"]?.ToString() ?? string.Empty,
            Formula = reader["Formula"]?.ToString() ?? string.Empty,
            NDeclarationId = reader["NDeclarationId"] == DBNull.Value ? null : Convert.ToDecimal(reader["NDeclarationId"]),
            IsFormulaReq = reader["IsFormulaReq"] != DBNull.Value && Convert.ToBoolean(reader["IsFormulaReq"]),
            CalculationSequenceOrder = reader["CalculationSequenceOrder"] == DBNull.Value ? null : Convert.ToDecimal(reader["CalculationSequenceOrder"]),
            RoundOffTo = reader["RoundOffTo"]?.ToString() ?? string.Empty,
            RoundOffValue = reader["RoundOffValue"] == DBNull.Value ? null : Convert.ToByte(reader["RoundOffValue"]),
            TaxAdjustmentChk = reader["TaxAdjustmentChk"] != DBNull.Value && Convert.ToBoolean(reader["TaxAdjustmentChk"]),
            IsDeleted = reader["IsDeleted"] != DBNull.Value && Convert.ToBoolean(reader["IsDeleted"])
        };
    }

    private async Task<bool> HasIsDeletedColumnAsync()
    {
        if (_hasIsDeletedColumn.HasValue)
        {
            return _hasIsDeletedColumn.Value;
        }

        const string sql = """
            SELECT CASE
                WHEN COL_LENGTH('dbo.TaxComponentMaster', 'IsDeleted') IS NULL THEN 0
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
