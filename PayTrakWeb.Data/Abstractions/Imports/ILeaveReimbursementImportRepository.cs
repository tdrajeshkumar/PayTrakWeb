using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface ILeaveReimbursementImportRepository
{
    Task<IReadOnlyList<ImportLookupItemRecord>> GetLeaveTypesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImportLookupItemRecord>> GetReimbursementTypesAsync(CancellationToken cancellationToken = default);

    Task UpsertLeaveBalanceAsync(LeaveBalanceImportRecord record, CancellationToken cancellationToken = default);

    Task UpsertReimbursementEligibilityAsync(ReimbursementEligibilityImportRecord record, CancellationToken cancellationToken = default);

    Task UpsertReimbursementClaimAsync(ReimbursementClaimImportRecord record, CancellationToken cancellationToken = default);

    Task UpsertPreviousYearBalanceAsync(PreviousYearBalanceImportRecord record, CancellationToken cancellationToken = default);
}
