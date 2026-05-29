using PayTrakWeb.Business.Transactions.Tax.Models;

namespace PayTrakWeb.Business.Transactions.Tax.Contracts;

public interface ITaxWorkspaceService
{
    Task<IReadOnlyList<TaxWorkspaceEmployee>> GetEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<TaxWorkspaceEmployee> ValidateEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default);

    Task<TaxEntryWorkspace> GetTaxEntryAsync(
        int payGroupId,
        string employeeCode,
        int financialYear,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaxTdsLocation>> GetTdsLocationsAsync(CancellationToken cancellationToken = default);

    Task SaveTaxEntryAsync(TaxEntrySaveRequest request, CancellationToken cancellationToken = default);
}
