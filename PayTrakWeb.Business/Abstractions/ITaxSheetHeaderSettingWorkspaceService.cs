using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface ITaxSheetHeaderSettingWorkspaceService
{
    Task<TaxSheetHeaderSettingWorkspaceDto> BuildAsync();

    Task<OperationResultDto> SaveAsync(
        string workspaceVersion,
        IReadOnlyList<TaxSheetHeaderSettingRowDto> rows,
        string ownerId);
}
