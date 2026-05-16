using PayTrakWeb.Business.Dtos.Transactions;

namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionEmployeeService
{
    Task<List<TransactionEmployeeDto>> GetEmployeesAsync(
        TransactionModuleType moduleType,
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default);
}
