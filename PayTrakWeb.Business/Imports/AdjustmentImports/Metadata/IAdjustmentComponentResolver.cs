using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public interface IAdjustmentComponentResolver
{
    Task<AdjustmentComponentResolutionResult> ResolveAsync(
        AdjustmentImportContext context,
        string componentCode,
        CancellationToken cancellationToken = default);
}
