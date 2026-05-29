using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IImportValidationRule
{
    string RuleName { get; }

    IReadOnlyCollection<string> SupportedImportTypes { get; }

    int Order { get; }

    Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default);
}
