using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class RequiredColumnsImportValidationRule : IImportValidationRule
{
    public string RuleName => "RequiredColumns";

    public IReadOnlyCollection<string> SupportedImportTypes => [ImportTypes.FixedSalary];

    public int Order => 10;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var result = new ImportValidationResult { IsValid = true };
        foreach (var requiredHeader in context.Definition.RequiredHeaders)
        {
            if (!context.Workbook.Headers.Any(header => string.Equals(header, requiredHeader, StringComparison.OrdinalIgnoreCase)))
            {
                result.IsValid = false;
                result.Errors.Add($"Required header '{requiredHeader}' is missing.");
            }
        }

        if (!context.Workbook.Headers.Any(header => context.ComponentCodes.Contains(header, StringComparer.OrdinalIgnoreCase)))
        {
            result.IsValid = false;
            result.Errors.Add("At least one importable fixed salary component column is required.");
        }

        return Task.FromResult(result);
    }
}
