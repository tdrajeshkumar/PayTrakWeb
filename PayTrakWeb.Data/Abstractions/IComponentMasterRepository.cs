using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface IComponentMasterRepository
{
    Task<List<ComponentGridRowModel>> GetAllAsync();

    Task<List<ComponentGridRowModel>> SearchAsync(string search);

    Task<ComponentMasterModel?> GetByIdAsync(int id);

    Task<int> InsertAsync(ComponentMasterModel model);

    Task<int> UpdateAsync(ComponentMasterModel model);

    Task<bool> SoftDeleteAsync(int id);

    Task<bool> ExistsByNameAsync(string name, int excludeId);

    Task<bool> ExistsByShortNameAsync(string shortName, int excludeId);

    Task<List<PayGroupSelectionModel>> GetPayGroupsAsync(int componentId);

    Task<IReadOnlyList<LookupItemModel>> GetComponentTypesAsync();

    Task<IReadOnlyList<LookupItemModel>> GetDataTypesAsync();

    Task<IReadOnlyList<LookupItemModel>> GetCalculationTypesAsync();
}
