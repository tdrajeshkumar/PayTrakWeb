using PayTrakWeb.Business.Transactions.LeaveEntry.Models;

namespace PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;

public interface ILeaveEntryWorkspaceService
{
    Task<LeaveEntryWorkspace> LoadAsync(
        LeaveEntryWorkspaceRequest request,
        CancellationToken cancellationToken = default);

    Task<LeaveEntrySaveResult> SaveAsync(
        LeaveEntrySaveRequest request,
        CancellationToken cancellationToken = default);
}
