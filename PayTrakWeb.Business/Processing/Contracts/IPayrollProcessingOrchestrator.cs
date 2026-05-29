using PayTrakWeb.Business.Processing.Models;

namespace PayTrakWeb.Business.Processing.Contracts;

public interface IPayrollProcessingOrchestrator
{
    bool HasRunningJobs { get; }

    Task<Guid> StartAsync(PayrollProcessStartRequest request);

    PayrollProcessJobSnapshot? GetSnapshot(Guid jobId);
}
