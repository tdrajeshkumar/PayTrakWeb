using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IFixedSalaryImportMetadataService
{
    Task<IReadOnlyList<FixedSalaryImportComponent>> GetImportableComponentsAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<IReadOnlySet<string>> GetEmployeeCodesAsync(int payGroupId, CancellationToken cancellationToken = default);
}
