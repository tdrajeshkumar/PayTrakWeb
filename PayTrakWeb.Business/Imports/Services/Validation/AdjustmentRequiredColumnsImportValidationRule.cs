using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentRequiredColumnsImportValidationRule : IImportValidationRule
{
    private static readonly string[] RequiredColumns = ["EmployeeCode", "ComponentCode", "Amount"];

    public string RuleName => "RequiredColumns";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 10;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var headers = new HashSet<string>(
            context.Workbook.Headers.Where(header => !string.IsNullOrWhiteSpace(header)).Select(header => header.Trim()),
            StringComparer.OrdinalIgnoreCase);

        var missing = RequiredColumns.Where(column => !headers.Contains(column)).ToList();
        return Task.FromResult(new ImportValidationResult
        {
            IsValid = missing.Count == 0,
            Errors = missing.Count > 0
                ? [$"Required adjustment import columns are missing: {string.Join(", ", missing)}."]
                : []
        });
    }
}
