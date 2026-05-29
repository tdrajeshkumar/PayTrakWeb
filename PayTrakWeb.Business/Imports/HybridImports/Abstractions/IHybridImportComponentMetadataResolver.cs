using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Abstractions;

public interface IHybridImportComponentMetadataResolver
{
    Task<IReadOnlyList<HybridImportComponentDescriptor>> ResolveAsync(
        HybridImportContextRequest request,
        CancellationToken cancellationToken = default);
}
