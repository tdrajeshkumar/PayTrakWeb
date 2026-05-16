using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class TransactionEmployeeService : ITransactionEmployeeService
{
    private readonly ITransactionEmployeeRepository _repository;
    private readonly ITransactionModuleResolver _moduleResolver;

    public TransactionEmployeeService(
        ITransactionEmployeeRepository repository,
        ITransactionModuleResolver moduleResolver)
    {
        _repository = repository;
        _moduleResolver = moduleResolver;
    }

    public async Task<List<TransactionEmployeeDto>> GetEmployeesAsync(
        TransactionModuleType moduleType,
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        TransactionServiceGuard.ResolveModule(_moduleResolver, moduleType);
        TransactionServiceGuard.EnsurePayGroupSelected(filter.PayGroupId);

        var employees = await _repository.GetEmployeesAsync(
            filter.PayGroupId,
            filter.SearchText,
            cancellationToken);

        return employees.Select(record => new TransactionEmployeeDto
        {
            Id = record.Id,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName,
            IsSelected = record.IsSelected
        }).ToList();
    }
}
