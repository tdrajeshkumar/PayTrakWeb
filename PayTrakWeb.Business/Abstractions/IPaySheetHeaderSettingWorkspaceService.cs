using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface IPaySheetHeaderSettingWorkspaceService
{
    Task<PaySheetHeaderSettingWorkspaceDto> BuildAsync(int payGroupId);

    Task<OperationResultDto> SaveAsync(int payGroupId, IReadOnlyList<PaySheetHeaderSelectionDto> selections, string ownerId);
}
