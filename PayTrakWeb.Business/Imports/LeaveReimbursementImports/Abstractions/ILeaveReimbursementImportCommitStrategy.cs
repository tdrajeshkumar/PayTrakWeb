using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;

public interface ILeaveReimbursementImportCommitStrategy
{
    string ImportType { get; }

    Task<int> CommitAsync(ImportSession session, IReadOnlyList<LeaveReimbursementImportStageRow> rows, CancellationToken cancellationToken = default);
}
