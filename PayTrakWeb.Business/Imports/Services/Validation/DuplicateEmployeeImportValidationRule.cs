using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class DuplicateEmployeeImportValidationRule : IImportValidationRule
{
    public string RuleName => "DuplicateEmployee";

    public IReadOnlyCollection<string> SupportedImportTypes => [ImportTypes.FixedSalary];

    public int Order => 30;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var duplicateCount = context.Workbook.Rows
            .Select(row => row.TryGetValue("EmpCode", out var value) ? Convert.ToString(value)?.Trim() : string.Empty)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .GroupBy(value => value!, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Sum(group => group.Count());

        return Task.FromResult(new ImportValidationResult
        {
            IsValid = duplicateCount == 0,
            DuplicateRowCount = duplicateCount,
            InvalidRowCount = duplicateCount,
            Errors = duplicateCount > 0 ? ["Duplicate employee codes were found in the uploaded workbook."] : []
        });
    }
}
