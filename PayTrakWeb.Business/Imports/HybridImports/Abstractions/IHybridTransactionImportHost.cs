using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Abstractions;

public interface IHybridTransactionImportHost
{
    Task<HybridTransactionImportHostContext> LoadAsync(
        HybridImportContextRequest request,
        CancellationToken cancellationToken = default);
}
