using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface IViewTaxDataWorkspaceService
{
    Task<IReadOnlyList<(string EmployeeCode, string EmployeeName)>> LoadEmployeesAsync(
        int payGroupId,
        bool showInactive,
        CancellationToken cancellationToken = default);

    Task<ViewTaxDataSharedGridDto> LoadSharedGridAsync(
        int payGroupId,
        string employeeCode,
        int wageMonth,
        int wageYear,
        CancellationToken cancellationToken = default);
}
