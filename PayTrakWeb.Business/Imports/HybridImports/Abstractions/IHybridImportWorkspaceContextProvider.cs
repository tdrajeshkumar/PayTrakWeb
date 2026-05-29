using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Abstractions;

public interface IHybridImportWorkspaceContextProvider
{
    Task<HybridImportWorkspaceContext> GetAsync(
        HybridImportContextRequest request,
        CancellationToken cancellationToken = default);
}
