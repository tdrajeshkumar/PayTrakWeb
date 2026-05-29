using System.Data;

namespace PayTrakWeb.Data.Abstractions;

public interface IViewSalaryDataRepository
{
    Task<DataTable> GetSharedSalaryDataAsync(
        int payGroupId,
        string employeeCode,
        int wageYear,
        string wageMonthCode,
        int calculationTypeId,
        int componentTypeId,
        CancellationToken cancellationToken = default);
}
