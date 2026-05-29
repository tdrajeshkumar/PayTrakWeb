using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Data.Abstractions.Imports;

public interface IImportWorkflowDefinitionRepository
{
    Task<IReadOnlyList<ImportWorkflowDefinitionRecord>> GetAllAsync(CancellationToken cancellationToken = default);

    Task UpsertAsync(IReadOnlyCollection<ImportWorkflowDefinitionRecord> definitions, CancellationToken cancellationToken = default);

    Task<string?> GetLastWorkbookPathAsync(CancellationToken cancellationToken = default);

    Task SaveLastWorkbookPathAsync(string workbookPath, CancellationToken cancellationToken = default);
}
