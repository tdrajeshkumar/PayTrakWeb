using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Abstractions;

public interface IHybridImportValidationContextResolver
{
    Task<HybridImportValidationContext> ResolveAsync(
        HybridImportContextRequest request,
        IReadOnlyList<HybridImportComponentDescriptor> components,
        CancellationToken cancellationToken = default);
}
