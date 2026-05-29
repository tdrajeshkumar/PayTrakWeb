using PayTrakWeb.Data.Models.RevokeProcess;

namespace PayTrakWeb.Data.Abstractions.RevokeProcess;

public interface IRevokeProcessRepository
{
    Task<RevokeReadinessSummaryRecord> GetReadinessSummaryAsync(
        RevokeProcessContextRecord context,
        CancellationToken cancellationToken = default);

    Task ExecuteReopenAsync(
        RevokeProcessContextRecord context,
        RevokeReadinessSummaryRecord summary,
        RevokeProcessAuditRecord audit,
        CancellationToken cancellationToken = default);

    Task WriteAuditAsync(
        RevokeProcessAuditRecord audit,
        CancellationToken cancellationToken = default);
}
