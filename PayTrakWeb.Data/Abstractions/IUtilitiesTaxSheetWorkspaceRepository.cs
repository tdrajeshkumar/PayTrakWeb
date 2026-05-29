using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions;

public interface IUtilitiesTaxSheetWorkspaceRepository
{
    Task<IReadOnlyList<TaxSheetFilterValueRecord>> GetFilterValuesAsync(
        string filterKey,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaxSheetEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        int activeStatusId,
        TaxSheetEmployeeFilterRecord filter,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaxHeaderMetadataRecord>> GetTaxHeaderMetadataAsync(
        CancellationToken cancellationToken = default);
}
