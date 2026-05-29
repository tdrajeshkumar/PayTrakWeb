using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportSessionRecoveryService
{
    Task<ImportSession?> RecoverAsync(Guid sessionId);

    Task<bool> CanResumeAsync(Guid sessionId);

    Task ResumeAsync(Guid sessionId);
}
