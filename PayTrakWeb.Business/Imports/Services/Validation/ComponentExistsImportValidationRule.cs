using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class ComponentExistsImportValidationRule : IImportValidationRule
{
    public string RuleName => "ComponentExists";

    public IReadOnlyCollection<string> SupportedImportTypes => [ImportTypes.FixedSalary];

    public int Order => 20;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var componentLookup = new HashSet<string>(context.ComponentCodes, StringComparer.OrdinalIgnoreCase);
        var invalidHeaders = context.Workbook.Headers
            .Where(header => !string.IsNullOrWhiteSpace(header))
            .Where(header => !context.Definition.RequiredHeaders.Contains(header, StringComparer.OrdinalIgnoreCase))
            .Where(header => !componentLookup.Contains(header))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return Task.FromResult(new ImportValidationResult
        {
            IsValid = invalidHeaders.Count == 0,
            InvalidRowCount = invalidHeaders.Count > 0 ? context.Workbook.Rows.Count : 0,
            Errors = invalidHeaders.Count > 0
                ? [$"Unsupported component columns were found: {string.Join(", ", invalidHeaders)}."]
                : []
        });
    }
}
