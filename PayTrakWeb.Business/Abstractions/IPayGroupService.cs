using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface IPayGroupService
{
    Task<List<PayGroupDto>> GetAllAsync();

    Task<List<PayGroupDto>> SearchAsync(string search);

    Task<PayGroupDto?> GetByIdAsync(int id);

    Task<List<ComponentDto>> GetAllComponentsAsync();

    Task<List<ComponentDto>> GetMappedComponentsAsync(int payGroupId);

    Task<OperationResultDto> SaveAsync(PayGroupDto dto);
}
