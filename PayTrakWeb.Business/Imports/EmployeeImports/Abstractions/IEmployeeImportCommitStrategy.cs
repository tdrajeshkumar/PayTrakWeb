using PayTrakWeb.Business.Imports.EmployeeImports.Models;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;

public interface IEmployeeImportCommitStrategy
{
    string ImportType { get; }

    Task<int> CommitAsync(ImportSession session, IReadOnlyList<EmployeeImportStageRow> rows, CancellationToken cancellationToken = default);
}
