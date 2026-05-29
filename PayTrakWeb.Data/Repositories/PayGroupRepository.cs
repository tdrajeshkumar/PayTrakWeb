using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;
using System.Data;

namespace PayTrakWeb.Data.Repositories;

public class PayGroupRepository : IPayGroupRepository
{
    private readonly string _connectionString;

    public PayGroupRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
    }

    public async Task<DataTable> GetAllAsync()
    {
        DataTable dt = new();

        using SqlConnection con = new(_connectionString);

        string query = @"
        select Id, Name, ShortName
        from PayGroupMaster
        order by Name";

        using SqlCommand cmd = new(query, con);

        using SqlDataAdapter da = new(cmd);

        da.Fill(dt);

        return await Task.FromResult(dt);
    }

    public async Task<DataTable> SearchAsync(string search)
    {
        DataTable dt = new();

        using SqlConnection con = new(_connectionString);

        string query = @"
        select Id, Name, ShortName
        from PayGroupMaster
        where Name like @Search + '%'
        order by Name";

        using SqlCommand cmd = new(query, con);

        cmd.Parameters.AddWithValue("@Search", search);

        using SqlDataAdapter da = new(cmd);

        da.Fill(dt);

        return await Task.FromResult(dt);
    }

    public async Task<PayGroupModel?> GetByIdAsync(int id)
    {
        PayGroupModel? model = null;

        using SqlConnection con = new(_connectionString);

        string query = @"
        select *
        from PayGroupMaster
        where Id=@Id";

        using SqlCommand cmd = new(query, con);

        cmd.Parameters.AddWithValue("@Id", id);

        await con.OpenAsync();

        using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        if (await dr.ReadAsync())
        {
            model = new PayGroupModel
            {
                Id = Convert.ToInt32(dr["Id"]),
                Name = dr["Name"].ToString() ?? string.Empty,
                ShortName = dr["ShortName"].ToString() ?? string.Empty,
                WageDateFrom = dr["WageDateFrom"].ToString() ?? string.Empty,
                WageDateTo = dr["WageDateTo"].ToString() ?? string.Empty,
                AttDateFrom = dr["AttDateFrom"].ToString() ?? string.Empty,
                AttDateTo = dr["AttDateTo"].ToString() ?? string.Empty,
                WageCalType = dr["WageCalType"].ToString() ?? string.Empty,
                FixedDays = dr["FixedDays"].ToString() ?? string.Empty,
                ProcessMonth = dr["ProcessMonth"].ToString() ?? string.Empty
            };
        }

        return model;
    }

    public async Task<List<ComponentModel>> GetAllComponentsAsync()
    {
        List<ComponentModel> list = new();

        using SqlConnection con = new(_connectionString);

        string query = @"
        select
            Id,
            Name,
            ShortName
        from ComponentMaster
        order by Name";

        using SqlCommand cmd = new(query, con);

        await con.OpenAsync();

        using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            list.Add(new ComponentModel
            {
                Id = Convert.ToInt32(dr["Id"]),
                Name = dr["Name"].ToString() ?? string.Empty,
                ShortName = dr["ShortName"].ToString() ?? string.Empty
            });
        }

        return list;
    }

    public async Task<List<ComponentModel>> GetMappedComponentsAsync(int payGroupId)
    {
        List<ComponentModel> list = new();

        using SqlConnection con = new(_connectionString);

        string query = @"
        select CM.Id, CM.Name, CM.ShortName
        from PayGroupDetails PGD
        inner join ComponentMaster CM
            on PGD.ComponentId = CM.Id
        where PGD.PayGroupId = @PayGroupId";

        using SqlCommand cmd = new(query, con);

        cmd.Parameters.AddWithValue("@PayGroupId", payGroupId);

        await con.OpenAsync();

        using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            list.Add(new ComponentModel
            {
                Id = Convert.ToInt32(dr["Id"]),
                Name = dr["Name"].ToString() ?? string.Empty,
                ShortName = dr["ShortName"].ToString() ?? string.Empty
            });
        }

        return list;
    }

    public async Task<int> SaveAsync(PayGroupModel model)
    {
        using SqlConnection con = new(_connectionString);

        await con.OpenAsync();

        if (model.Id == 0)
        {
            string insertQuery = @"
            insert into PayGroupMaster
            (
                Name,
                ShortName,
                WageDateFrom,
                WageDateTo,
                AttDateFrom,
                AttDateTo,
                WageCalType,
                FixedDays,
                ProcessMonth
            )
            values
            (
                @Name,
                @ShortName,
                @WageDateFrom,
                @WageDateTo,
                @AttDateFrom,
                @AttDateTo,
                @WageCalType,
                @FixedDays,
                @ProcessMonth
            );

            select cast(scope_identity() as int);
        ";

            using SqlCommand cmd = new(insertQuery, con);

            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@ShortName", model.ShortName);
            cmd.Parameters.AddWithValue("@WageDateFrom", model.WageDateFrom);
            cmd.Parameters.AddWithValue("@WageDateTo", model.WageDateTo);
            cmd.Parameters.AddWithValue("@AttDateFrom", model.AttDateFrom);
            cmd.Parameters.AddWithValue("@AttDateTo", model.AttDateTo);
            cmd.Parameters.AddWithValue("@WageCalType", model.WageCalType);
            cmd.Parameters.AddWithValue("@FixedDays", model.FixedDays ?? "");
            cmd.Parameters.AddWithValue("@ProcessMonth", model.ProcessMonth);

            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }
        else
        {
            string updateQuery = @"
            update PayGroupMaster
            set
                Name = @Name,
                ShortName = @ShortName,
                WageDateFrom = @WageDateFrom,
                WageDateTo = @WageDateTo,
                AttDateFrom = @AttDateFrom,
                AttDateTo = @AttDateTo,
                WageCalType = @WageCalType,
                FixedDays = @FixedDays
            where Id = @Id
        ";

            using SqlCommand cmd = new(updateQuery, con);

            cmd.Parameters.AddWithValue("@Id", model.Id);
            cmd.Parameters.AddWithValue("@Name", model.Name);
            cmd.Parameters.AddWithValue("@ShortName", model.ShortName);
            cmd.Parameters.AddWithValue("@WageDateFrom", model.WageDateFrom);
            cmd.Parameters.AddWithValue("@WageDateTo", model.WageDateTo);
            cmd.Parameters.AddWithValue("@AttDateFrom", model.AttDateFrom);
            cmd.Parameters.AddWithValue("@AttDateTo", model.AttDateTo);
            cmd.Parameters.AddWithValue("@WageCalType", model.WageCalType);
            cmd.Parameters.AddWithValue("@FixedDays", model.FixedDays ?? "");

            await cmd.ExecuteNonQueryAsync();

            return model.Id;
        }
    }

    public async Task DeleteMappingsAsync(int payGroupId)
    {
        using SqlConnection con = new(_connectionString);

        string query = @"
        delete from PayGroupDetails
        where PayGroupId = @PayGroupId";

        using SqlCommand cmd = new(query, con);

        cmd.Parameters.AddWithValue("@PayGroupId", payGroupId);

        await con.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task InsertMappingAsync(int payGroupId, int componentId)
    {
        using SqlConnection con = new(_connectionString);

        string query = @"
        insert into PayGroupDetails
        (
            PayGroupId,
            ComponentId
        )
        values
        (
            @PayGroupId,
            @ComponentId
        )";

        using SqlCommand cmd = new(query, con);

        cmd.Parameters.AddWithValue("@PayGroupId", payGroupId);
        cmd.Parameters.AddWithValue("@ComponentId", componentId);

        await con.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task ReplaceMappingsAsync(int payGroupId, IReadOnlyList<int> componentIds)
    {
        using SqlConnection con = new(_connectionString);
        await con.OpenAsync();
        using var transaction = await con.BeginTransactionAsync();

        try
        {
            const string deleteQuery = @"
            delete from PayGroupDetails
            where PayGroupId = @PayGroupId";

            using (SqlCommand deleteCommand = new(deleteQuery, con, (SqlTransaction)transaction))
            {
                deleteCommand.Parameters.AddWithValue("@PayGroupId", payGroupId);
                await deleteCommand.ExecuteNonQueryAsync();
            }

            if (componentIds.Count > 0)
            {
                const string insertQuery = @"
                insert into PayGroupDetails
                (
                    PayGroupId,
                    ComponentId
                )
                values
                (
                    @PayGroupId,
                    @ComponentId
                )";

                foreach (var componentId in componentIds.Distinct())
                {
                    using SqlCommand insertCommand = new(insertQuery, con, (SqlTransaction)transaction);
                    insertCommand.Parameters.AddWithValue("@PayGroupId", payGroupId);
                    insertCommand.Parameters.AddWithValue("@ComponentId", componentId);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
