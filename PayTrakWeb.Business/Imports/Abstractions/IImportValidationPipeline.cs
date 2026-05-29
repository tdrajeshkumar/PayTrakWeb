using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportValidationPipeline
{
    Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default);
}
