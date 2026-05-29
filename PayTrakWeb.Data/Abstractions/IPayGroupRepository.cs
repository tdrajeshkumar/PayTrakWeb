using System.Data;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface IPayGroupRepository
{
    Task<DataTable> GetAllAsync();

    Task<DataTable> SearchAsync(string search);

    Task<PayGroupModel?> GetByIdAsync(int id);

    Task<List<ComponentModel>> GetAllComponentsAsync();

    Task<List<ComponentModel>> GetMappedComponentsAsync(int payGroupId);

    Task<int> SaveAsync(PayGroupModel model);

    Task DeleteMappingsAsync(int payGroupId);

    Task InsertMappingAsync(int payGroupId, int componentId);

    Task ReplaceMappingsAsync(int payGroupId, IReadOnlyList<int> componentIds);
}
