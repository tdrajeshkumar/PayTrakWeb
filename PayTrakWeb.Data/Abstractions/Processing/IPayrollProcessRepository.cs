using PayTrakWeb.Data.Models.Processing;

namespace PayTrakWeb.Data.Abstractions.Processing;

public interface IPayrollProcessRepository
{
    Task<PayrollOperationalStateRecord> GetOperationalStateAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<PayrollLaunchReadinessRecord> GetLaunchReadinessAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PayrollProcessEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        string? searchText,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PayrollProcessEmployeeRecord>> LoadSelectedEmployeesAsync(
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task SaveSelectedEmployeesAsync(
        int payGroupId,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default);

    Task ClearSelectedEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task ExecutePayrollProcessAsync(int payGroupId, CancellationToken cancellationToken = default);
}
