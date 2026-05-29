using PayTrakWeb.Business.Adjustments.Contracts;

namespace PayTrakWeb.Business.Adjustments.Workflow;

public interface IManualAdjustmentWorkflowService
{
    Task<CreateManualAdjustmentResult> CreateAsync(
        CreateManualAdjustmentRequest request,
        CancellationToken cancellationToken = default);

    Task<ValidateManualAdjustmentResult> ValidateAsync(
        ValidateManualAdjustmentRequest request,
        CancellationToken cancellationToken = default);

    Task<CommitManualAdjustmentResult> CommitAsync(
        CommitManualAdjustmentRequest request,
        CancellationToken cancellationToken = default);
}
