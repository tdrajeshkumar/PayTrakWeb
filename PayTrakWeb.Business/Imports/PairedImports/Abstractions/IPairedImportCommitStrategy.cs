using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Imports.PairedImports.Models;

namespace PayTrakWeb.Business.Imports.PairedImports.Abstractions;

public interface IPairedImportCommitStrategy
{
    string ImportType { get; }

    Task<int> CommitAsync(ImportSession session, IReadOnlyList<PairedImportStageRow> rows, CancellationToken cancellationToken = default);
}
