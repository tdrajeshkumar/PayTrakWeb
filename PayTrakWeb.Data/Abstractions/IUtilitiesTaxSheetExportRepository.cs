using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions;

public interface IUtilitiesTaxSheetExportRepository
{
    Task<TaxSheetWorkbookDataRecord> GetTaxSheetWorkbookDataAsync(
        string employeeCode,
        DateTime wagePeriodStartDate,
        DateTime wagePeriodEndDate,
        CancellationToken cancellationToken = default);
}
