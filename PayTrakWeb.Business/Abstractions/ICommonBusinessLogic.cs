using System.Data;

namespace PayTrakWeb.Business.Abstractions
{
    public interface ICommonBusinessLogic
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
    }
}
