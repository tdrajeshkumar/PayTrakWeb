using System.Data;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Data.Abstractions;

public interface IViewTaxDataRepository
{
    Task<IReadOnlyList<ViewTaxDataEmployeeRecord>> GetEmployeesAsync(
        int payGroupId,
        bool showInactive,
        CancellationToken cancellationToken = default);

    Task<DataTable> GetSharedTaxDataAsync(
        string employeeCode,
        int wageYear,
        string wageMonthCode,
        CancellationToken cancellationToken = default);
}
