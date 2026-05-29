using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportSchemaValidator : IImportSchemaValidator
{
    public Task<ImportValidationResult> ValidateAsync(
        ImportDefinition definition,
        ImportWorkbookResult workbook,
        IReadOnlyCollection<string> allowedHeaders,
        CancellationToken cancellationToken = default)
    {
        var result = new ImportValidationResult
        {
            IsValid = true
        };

        var headerLookup = workbook.Headers
            .Where(header => !string.IsNullOrWhiteSpace(header))
            .Select(header => header.Trim())
            .ToList();

        foreach (var requiredHeader in definition.RequiredHeaders)
        {
            if (!headerLookup.Any(header => string.Equals(header, requiredHeader, StringComparison.OrdinalIgnoreCase)))
            {
                result.IsValid = false;
                result.Errors.Add($"Required header '{requiredHeader}' is missing.");
            }
        }

        var duplicateHeaders = headerLookup
            .GroupBy(header => header, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        foreach (var duplicateHeader in duplicateHeaders)
        {
            result.IsValid = false;
            result.Errors.Add($"Header '{duplicateHeader}' is duplicated.");
        }

        var allowedLookup = new HashSet<string>(allowedHeaders, StringComparer.OrdinalIgnoreCase);
        var unexpectedHeaders = headerLookup
            .Where(header => !allowedLookup.Contains(header))
            .ToList();

        if (!definition.AllowUnexpectedHeaders)
        {
            foreach (var unexpectedHeader in unexpectedHeaders)
            {
                result.IsValid = false;
                result.Errors.Add($"Header '{unexpectedHeader}' is not valid for this import.");
            }
        }

        if (definition.MinimumColumnCount > 0 && headerLookup.Count < definition.MinimumColumnCount)
        {
            result.IsValid = false;
            result.Errors.Add($"At least {definition.MinimumColumnCount} columns are required for this import.");
        }

        return Task.FromResult(result);
    }
}
