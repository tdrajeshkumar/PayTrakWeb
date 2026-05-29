using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportWorkflowRegistryService
{
    Task<ImportWorkflowRegistryWorkspace> GetWorkspaceAsync(CancellationToken cancellationToken = default);

    Task<ImportWorkflowRegistryWorkspace> AnalyzeWorkbookAsync(
        string fileName,
        Stream stream,
        CancellationToken cancellationToken = default);

    Task<ImportWorkflowRegistryWorkspace> AnalyzeWorkbookFromPathAsync(
        string workbookPath,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ImportWorkflowDefinition>> SaveMappingsAsync(
        IReadOnlyCollection<ImportWorkflowDefinition> mappings,
        string userName,
        CancellationToken cancellationToken = default);
}
