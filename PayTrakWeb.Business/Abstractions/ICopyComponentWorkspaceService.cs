using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions;

public interface ICopyComponentWorkspaceService
{
    Task<CopyComponentWorkspaceDto> BuildAsync(int sourcePayGroupId, int targetPayGroupId);

    Task<OperationResultDto> SaveAsync(int sourcePayGroupId, int targetPayGroupId, IReadOnlyList<int> selectedComponentIds);
}
