using PayTrakWeb.Business.Transactions.Declarations.Models;

namespace PayTrakWeb.Business.Transactions.Declarations.Contracts;

public interface IDeclarationEntryService
{
    Task<IReadOnlyList<DeclarationEmployee>> GetEmployeesAsync(
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task<DeclarationEmployee> ValidateEmployeeAsync(
        int payGroupId,
        string employeeCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LicDetail>> GetLicDetailsAsync(
        int payGroupId,
        string employeeCode,
        CancellationToken cancellationToken = default);

    Task SaveLicDetailsAsync(
        LicDetailsSaveRequest request,
        CancellationToken cancellationToken = default);

    Task<RentReceipt> GetRentReceiptAsync(
        int payGroupId,
        string employeeCode,
        int financialYear,
        CancellationToken cancellationToken = default);

    Task SaveRentReceiptAsync(
        RentReceipt receipt,
        CancellationToken cancellationToken = default);
}
