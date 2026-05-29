using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class EmployeeExistsImportValidationRule : IImportValidationRule
{
    public string RuleName => "EmployeeExists";

    public IReadOnlyCollection<string> SupportedImportTypes => [ImportTypes.FixedSalary];

    public int Order => 40;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var invalidRows = context.Workbook.Rows.Count(row =>
        {
            var employeeCode = row.TryGetValue("EmpCode", out var value) ? Convert.ToString(value)?.Trim() : string.Empty;
            return !string.IsNullOrWhiteSpace(employeeCode) && !context.EmployeeCodes.Contains(employeeCode, StringComparer.OrdinalIgnoreCase);
        });

        return Task.FromResult(new ImportValidationResult
        {
            IsValid = invalidRows == 0,
            InvalidRowCount = invalidRows,
            Errors = invalidRows > 0 ? ["One or more employee codes are not part of the selected pay group."] : []
        });
    }
}
