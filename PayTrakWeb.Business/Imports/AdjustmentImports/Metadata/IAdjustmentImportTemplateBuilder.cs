using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public interface IAdjustmentImportTemplateBuilder
{
    Task<AdjustmentImportTemplateResult> BuildAsync(
        AdjustmentImportContext context,
        CancellationToken cancellationToken = default);
}
