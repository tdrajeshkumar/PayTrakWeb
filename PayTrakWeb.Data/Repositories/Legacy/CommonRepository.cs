using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;
using System.Data;

namespace PayTrakWeb.Data.Repositories.Legacy
{
    public class CommonRepository : ICommonRepository
    {
        private readonly string _defaultConnectionString;

        public CommonRepository(IConfiguration configuration)
        {
            _defaultConnectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public DataTable getDataTableRecord(
            string tableName,
            string columnName,
            string condition,
            string connectionString)
        {
            var sql = $"SELECT {columnName} FROM {tableName} WHERE {condition}";
            return StringgetDataTableRecord(sql, connectionString);
        }

        public DataTable StringgetDataTableRecord(string query, string connectionString)
        {
            var table = new DataTable();
            using var connection = new SqlConnection(ResolveConnectionString(connectionString));
            using var command = new SqlCommand(query, connection);
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public DataSet getDataSetRecord(string query, string connectionString)
        {
            var dataSet = new DataSet();
            using var connection = new SqlConnection(ResolveConnectionString(connectionString));
            using var command = new SqlCommand(query, connection);
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(dataSet);
            return dataSet;
        }

        public DataTable GetDataTableRecord(
            string tableName,
            string columnName,
            string condition,
            string connectionString)
        {
            return getDataTableRecord(tableName, columnName, condition, connectionString);
        }

        public DataTable ExecuteQuery(string query, string connectionString)
        {
            return StringgetDataTableRecord(query, connectionString);
        }

        public DataSet GetDataSet(string query, string connectionString)
        {
            return getDataSetRecord(query, connectionString);
        }

        public IReadOnlyList<LookupItemModel> GetLookupList(SqlDataReader reader)
        {
            var result = new List<LookupItemModel>();

            while (reader.Read())
            {
                result.Add(new LookupItemModel
                {
                    Id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"]?.ToString() ?? string.Empty
                });
            }

            return result;
        }

        public async Task<IReadOnlyList<IReadOnlyList<LookupItemModel>>> GetLookupMultiResultAsync(
            SqlCommand command,
            int resultCount,
            CancellationToken cancellationToken = default)
        {
            var resultSets = new List<IReadOnlyList<LookupItemModel>>();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            for (var index = 0; index < resultCount; index += 1)
            {
                resultSets.Add(GetLookupList(reader));

                if (index < resultCount - 1)
                {
                    await reader.NextResultAsync(cancellationToken);
                }
            }

            return resultSets;
        }

        private string ResolveConnectionString(string connectionString)
        {
            return string.IsNullOrWhiteSpace(connectionString) ? _defaultConnectionString : connectionString;
        }
    }
}
