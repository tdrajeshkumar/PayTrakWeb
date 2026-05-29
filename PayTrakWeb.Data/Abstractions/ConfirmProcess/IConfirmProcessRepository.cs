using PayTrakWeb.Data.Models.ConfirmProcess;

namespace PayTrakWeb.Data.Abstractions.ConfirmProcess;

public interface IConfirmProcessRepository
{
    Task<ConfirmReadinessSummaryRecord> GetReadinessSummaryAsync(
        ConfirmProcessContextRecord context,
        CancellationToken cancellationToken = default);

    Task ExecuteConfirmAsync(
        ConfirmProcessContextRecord context,
        ConfirmReadinessSummaryRecord summary,
        ConfirmProcessAuditRecord audit,
        CancellationToken cancellationToken = default);

    Task WriteAuditAsync(
        ConfirmProcessAuditRecord audit,
        CancellationToken cancellationToken = default);
}
