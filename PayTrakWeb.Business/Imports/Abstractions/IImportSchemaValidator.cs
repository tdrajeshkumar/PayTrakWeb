using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportSchemaValidator
{
    Task<ImportValidationResult> ValidateAsync(
        ImportDefinition definition,
        ImportWorkbookResult workbook,
        IReadOnlyCollection<string> allowedHeaders,
        CancellationToken cancellationToken = default);
}
