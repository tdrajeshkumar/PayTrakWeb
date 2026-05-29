using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Data.Abstractions.Transactions;

public interface ILeaveEntryRepository
{
    Task<LeaveEntryLookupRecord> GetLookupsAsync(CancellationToken cancellationToken = default);

    Task<LeaveEntryPayGroupPeriodRecord> GetPayGroupPeriodAsync(int payGroupId, CancellationToken cancellationToken = default);

    Task<LeaveEntryEmployeeRecord?> GetEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LeaveEntryRowRecord>> GetEntriesAsync(
        int payGroupId,
        string? employeeCode,
        int? leaveTypeId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        CancellationToken cancellationToken = default);

    Task<bool> HasLossOfPayOverlapAsync(
        string employeeCode,
        int payGroupId,
        DateTime fromDate,
        DateTime toDate,
        int excludeId,
        CancellationToken cancellationToken = default);

    Task<int> InsertStandardLeaveAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default);

    Task UpdateStandardLeaveAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default);

    Task<int> InsertLossOfPayAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default);

    Task UpdateLossOfPayAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default);

    Task WriteAuditAsync(LeaveEntryAuditRecord record, CancellationToken cancellationToken = default);
}
