using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IAdjustmentImportReferenceRepository
{
    Task<IReadOnlyDictionary<string, int>> GetEmployeeLookupAsync(
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, EmployeeReferenceRecord>> GetEmployeeDetailsLookupAsync(
        int payGroupId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExistingAdjustmentRecord>> GetExistingAdjustmentsAsync(
        int wageMonth,
        int wageYear,
        IReadOnlyCollection<string> employeeCodes,
        IReadOnlyCollection<string> componentCodes,
        CancellationToken cancellationToken = default);
}
