using PayTrakWeb.Business.Execution.Operational.Models;

namespace PayTrakWeb.Business.Execution.Operational.Abstractions;

public interface IOperationalContextService
{
    Task<OperationalContextResolutionResult> ResolveAsync(
        OperationalContextRequest request,
        CancellationToken cancellationToken = default);
}
