using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Data.Abstractions;

public interface ITaxComponentRepository
{
    Task<List<TaxComponentModel>> GetAllAsync();

    Task<List<TaxComponentModel>> SearchAsync(string search);

    Task<TaxComponentModel?> GetByIdAsync(int id);

    Task<int> InsertAsync(TaxComponentModel model);

    Task<int> UpdateAsync(TaxComponentModel model);

    Task<bool> SoftDeleteAsync(int id);

    Task<bool> ExistsByShortNameAsync(string shortName);

    Task<bool> ExistsByNameAsync(string name);
}
