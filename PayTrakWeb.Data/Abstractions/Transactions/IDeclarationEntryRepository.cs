using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions.Transactions;

public interface IDeclarationEntryRepository
{
    Task<IReadOnlyList<DeclarationEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task<DeclarationEmployeeRecord?> GetEmployeeAsync(
        int payGroupId,
        string employeeCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LicDetailRecord>> GetLicDetailsAsync(
        int payGroupId,
        string employeeCode,
        CancellationToken cancellationToken = default);

    Task SaveLicDetailsAsync(
        IReadOnlyList<LicDetailRecord> records,
        CancellationToken cancellationToken = default);

    Task<RentReceiptRecord> GetRentReceiptAsync(
        int payGroupId,
        string employeeCode,
        int financialYear,
        CancellationToken cancellationToken = default);

    Task SaveRentReceiptAsync(
        RentReceiptRecord record,
        CancellationToken cancellationToken = default);
}
