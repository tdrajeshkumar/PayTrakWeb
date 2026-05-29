using PayTrakWeb.Data.Models.Processing;

namespace PayTrakWeb.Data.Abstractions.Processing;

public interface IProcessStatusRepository
{
    Task<ProcessStatusRecord?> GetLatestAsync(CancellationToken cancellationToken = default);
}
