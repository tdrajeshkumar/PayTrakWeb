using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface IViewSalaryDataWorkspaceService
{
    Task<ViewSalaryDataSharedGridDto> LoadSharedGridAsync(
        int payGroupId,
        string employeeCode,
        int wageYear,
        string wageMonthCode,
        int calculationTypeId,
        int componentTypeId,
        CancellationToken cancellationToken = default);
}
