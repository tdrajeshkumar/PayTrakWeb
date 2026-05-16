using Microsoft.Data.SqlClient;
using PayTrakWeb.Data.Models;
using System.Data;

namespace PayTrakWeb.Data.Abstractions
{
    public interface ICommonRepository
    {
        DataTable GetDataTableRecord(
            string tableName,
            string columnName,
            string condition,
            string connectionString);

        DataTable ExecuteQuery(
            string query,
            string connectionString);

        DataSet GetDataSet(
            string query,
            string connectionString);

        IReadOnlyList<LookupItemModel> GetLookupList(SqlDataReader reader);

        Task<IReadOnlyList<IReadOnlyList<LookupItemModel>>> GetLookupMultiResultAsync(
            SqlCommand command,
            int resultCount,
            CancellationToken cancellationToken = default);
    }
}
