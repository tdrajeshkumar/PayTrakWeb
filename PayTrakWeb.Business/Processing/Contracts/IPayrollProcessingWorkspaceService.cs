using PayTrakWeb.Business.Processing.Models;

namespace PayTrakWeb.Business.Processing.Contracts;

public interface IPayrollProcessingWorkspaceService
{
    Task<PayrollOperationalState> GetOperationalStateAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<PayrollLaunchReadiness> GetLaunchReadinessAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PayrollProcessEmployee>> GetEmployeesAsync(
        int payGroupId,
        string? searchText,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PayrollProcessEmployee>> LoadSelectedEmployeesAsync(
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task SaveSelectedEmployeesAsync(
        int payGroupId,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default);

    Task ClearSelectedEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default);
}
