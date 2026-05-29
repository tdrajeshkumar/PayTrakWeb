using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions;

public interface IUtilitiesTaxRegisterRepository
{
    Task<TabularDataRecord> GetTaxRegisterAsync(
        string employeeCodesCsv,
        int payGroupId,
        DateTime wagePeriodStartDate,
        DateTime wagePeriodEndDate,
        int wageYear,
        int employeeStatus,
        CancellationToken cancellationToken = default);
}
