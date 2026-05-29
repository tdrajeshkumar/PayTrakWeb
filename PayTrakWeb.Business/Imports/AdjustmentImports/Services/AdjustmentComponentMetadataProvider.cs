using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;
using PayTrakWeb.Data.Abstractions.Imports;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentComponentMetadataProvider : IAdjustmentComponentMetadataProvider
{
    private readonly IAdjustmentComponentRepository _repository;

    public AdjustmentComponentMetadataProvider(IAdjustmentComponentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<AdjustmentComponentMetadata>> GetComponentsAsync(
        AdjustmentImportContext context,
        CancellationToken cancellationToken = default)
    {
        var records = await _repository.GetComponentsAsync(
                context.PayGroupId,
                AdjustmentImportTypeMapper.ToComponentTypeId(context.ImportType),
                cancellationToken)
            .ConfigureAwait(false);

        return records.Select(record => new AdjustmentComponentMetadata
        {
            ComponentId = record.ComponentId,
            ComponentCode = record.ComponentCode,
            ComponentName = record.ComponentName,
            IsMandatory = false,
            AllowNegative = record.AllowNegative,
            DisplayOrder = record.DisplayOrder,
            DecimalPrecision = record.DecimalPrecision
        }).ToList();
    }
}
