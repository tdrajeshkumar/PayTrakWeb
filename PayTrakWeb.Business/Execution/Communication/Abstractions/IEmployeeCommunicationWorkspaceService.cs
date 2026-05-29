using PayTrakWeb.Business.Execution.Communication.Models;

namespace PayTrakWeb.Business.Execution.Communication.Abstractions;

public interface IEmployeeCommunicationWorkspaceService
{
    Task<EmployeeCommunicationWorkspaceContext> BuildContextAsync(
        EmployeeCommunicationWorkspaceRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeCommunicationDistributionPackage> CreateDistributionPackageAsync(
        EmployeeCommunicationWorkspaceRequest request,
        CancellationToken cancellationToken = default);
}
