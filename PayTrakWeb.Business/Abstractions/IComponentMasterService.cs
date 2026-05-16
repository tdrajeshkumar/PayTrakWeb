using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface IComponentMasterService
{
    Task<List<ComponentGridRowDto>> GetAllAsync();

    Task<List<ComponentGridRowDto>> SearchAsync(string search);

    Task<ComponentMasterDto?> GetByIdAsync(int id);

    Task<List<PayGroupSelectionDto>> GetPayGroupsAsync(int componentId);

    Task<IReadOnlyList<LookupItemDto>> GetComponentTypesAsync();

    Task<IReadOnlyList<LookupItemDto>> GetDataTypesAsync();

    Task<IReadOnlyList<LookupItemDto>> GetCalculationTypesAsync();

    Task<int> SaveAsync(ComponentMasterDto dto);

    Task<int> UpdateAsync(ComponentMasterDto dto);

    Task<bool> SoftDeleteAsync(int id);
}
