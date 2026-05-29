using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Abstractions;

public interface IAdjustmentImportCommitStrategy
{
    Task<int> CommitAsync(
        AdjustmentImportContext context,
        CancellationToken cancellationToken = default);
}
