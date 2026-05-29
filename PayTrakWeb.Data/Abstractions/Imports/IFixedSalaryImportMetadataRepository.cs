using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IFixedSalaryImportMetadataRepository
{
    Task<IReadOnlyList<FixedSalaryImportComponentRecord>> GetImportableComponentsAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<IReadOnlySet<string>> GetEmployeeCodesAsync(int payGroupId, CancellationToken cancellationToken = default);
}
