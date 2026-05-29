using PayTrakWeb.Business.RevokeProcess.Models;

namespace PayTrakWeb.Business.RevokeProcess.Contracts;

public interface IRevokeProcessWorkflowService
{
    Task<RevokeProcessValidationResult> ValidateAsync(
        RevokeProcessContext context,
        CancellationToken cancellationToken = default);

    Task<RevokeProcessExecutionResult> RevokeAsync(
        RevokeProcessContext context,
        CancellationToken cancellationToken = default);
}
