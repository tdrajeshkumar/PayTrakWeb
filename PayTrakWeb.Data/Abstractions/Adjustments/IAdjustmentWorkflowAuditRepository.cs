using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Data.Abstractions.Adjustments;

public interface IAdjustmentWorkflowAuditRepository
{
    Task WriteAsync(AdjustmentWorkflowAuditRecord record, CancellationToken cancellationToken = default);
}
