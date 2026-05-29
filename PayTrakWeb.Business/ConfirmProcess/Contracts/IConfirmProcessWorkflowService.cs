using PayTrakWeb.Business.ConfirmProcess.Models;

namespace PayTrakWeb.Business.ConfirmProcess.Contracts;

public interface IConfirmProcessWorkflowService
{
    Task<ConfirmProcessValidationResult> ValidateAsync(
        ConfirmProcessContext context,
        CancellationToken cancellationToken = default);

    Task<ConfirmProcessExecutionResult> ConfirmAsync(
        ConfirmProcessContext context,
        CancellationToken cancellationToken = default);
}
