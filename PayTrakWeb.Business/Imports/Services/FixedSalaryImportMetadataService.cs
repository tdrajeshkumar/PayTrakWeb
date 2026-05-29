using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Data.Abstractions.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class FixedSalaryImportMetadataService : IFixedSalaryImportMetadataService
{
    private readonly IFixedSalaryImportMetadataRepository _repository;

    public FixedSalaryImportMetadataService(IFixedSalaryImportMetadataRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<FixedSalaryImportComponent>> GetImportableComponentsAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        var rows = await _repository.GetImportableComponentsAsync(payGroupId, cancellationToken).ConfigureAwait(false);
        return rows.Select(item => new FixedSalaryImportComponent
        {
            ComponentCode = item.ComponentCode,
            HeaderText = item.HeaderText,
            DisplayOrder = item.DisplayOrder
        }).ToList();
    }

    public Task<IReadOnlySet<string>> GetEmployeeCodesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        return _repository.GetEmployeeCodesAsync(payGroupId, cancellationToken);
    }
}
