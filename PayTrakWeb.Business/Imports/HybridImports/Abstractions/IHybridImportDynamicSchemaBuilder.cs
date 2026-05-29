using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Abstractions;

public interface IHybridImportDynamicSchemaBuilder
{
    Task<HybridImportSchemaDefinition> BuildAsync(
        HybridImportContextRequest request,
        HybridImportWorkspaceContext workspace,
        IReadOnlyList<HybridImportComponentDescriptor> components,
        CancellationToken cancellationToken = default);
}
