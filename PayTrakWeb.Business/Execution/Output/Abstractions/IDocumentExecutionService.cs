using PayTrakWeb.Business.Execution.Output.Models;

namespace PayTrakWeb.Business.Execution.Output.Abstractions;

public interface IDocumentExecutionService
{
    Task<DocumentExecutionResult> ExecuteAsync(
        DocumentExecutionRequest request,
        CancellationToken cancellationToken = default);

    Task<DocumentExecutionResult> CreatePackageAsync(
        DocumentPackageRequest request,
        CancellationToken cancellationToken = default);
}
