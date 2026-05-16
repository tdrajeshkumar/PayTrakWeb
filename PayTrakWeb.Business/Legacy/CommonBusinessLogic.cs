using System.Data;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Repositories.Legacy;

namespace PayTrakWeb.Business.Legacy
{
    public class CommonBusinessLogic : ICommonBusinessLogic
    {
        private readonly ICommonRepository _repository;

        public CommonBusinessLogic(ICommonRepository repository)
        {
            _repository = repository;
        }

        public CommonBusinessLogic()
        {
            _repository = null!;
        }

        public DataTable getDataTableRecord(
            string tableName,
            string columnName,
            string condition,
            string connectionString)
        {
            return ResolveRepository().getDataTableRecord(tableName, columnName, condition, connectionString);
        }

        public DataTable StringgetDataTableRecord(string query, string connectionString)
        {
            return ResolveRepository().StringgetDataTableRecord(query, connectionString);
        }

        public DataSet getDataSetRecord(string query, string connectionString)
        {
            return ResolveRepository().getDataSetRecord(query, connectionString);
        }

        public DataTable GetDataTableRecord(
            string tableName,
            string columnName,
            string condition,
            string connectionString)
        {
            return _repository.GetDataTableRecord(tableName, columnName, condition, connectionString);
        }

        public DataTable ExecuteQuery(string query, string connectionString)
        {
            return _repository.ExecuteQuery(query, connectionString);
        }

        public DataSet GetDataSet(string query, string connectionString)
        {
            return _repository.GetDataSet(query, connectionString);
        }

        private CommonRepository ResolveRepository()
        {
            if (_repository is CommonRepository commonRepository)
            {
                return commonRepository;
            }

            throw new InvalidOperationException("Legacy methods require CommonRepository-backed initialization.");
        }
    }
}
