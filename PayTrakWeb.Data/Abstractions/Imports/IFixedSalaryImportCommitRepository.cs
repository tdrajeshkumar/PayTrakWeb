using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IFixedSalaryImportCommitRepository
{
    Task<int> CommitAsync(
        int payGroupId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        IReadOnlyCollection<FixedSalaryImportDumpRecord> stagedRows,
        IReadOnlyCollection<string> allowedComponentCodes,
        Guid operationId,
        CancellationToken cancellationToken = default);
}
