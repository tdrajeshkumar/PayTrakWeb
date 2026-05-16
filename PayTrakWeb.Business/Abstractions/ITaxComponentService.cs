using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Abstractions;

public interface ITaxComponentService
{
    Task<List<TaxComponentDto>> GetAllAsync();

    Task<List<TaxComponentDto>> SearchAsync(string search);

    Task<TaxComponentDto?> GetByIdAsync(int id);

    Task<int> SaveAsync(TaxComponentDto dto);

    Task<int> UpdateAsync(TaxComponentDto dto);

    Task<bool> SoftDeleteAsync(int id);

    Task<bool> IsDuplicateShortNameAsync(string shortName);

    Task<bool> IsDuplicateDescriptionAsync(string description);
}
