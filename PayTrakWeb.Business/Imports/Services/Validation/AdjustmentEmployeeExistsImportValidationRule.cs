using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentEmployeeExistsImportValidationRule : IImportValidationRule
{
    public string RuleName => "EmployeeExists";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 20;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var result = new ImportValidationResult
        {
            IsValid = true
        };

        for (var index = 0; index < context.Workbook.Rows.Count; index++)
        {
            var row = context.Workbook.Rows[index];
            var employeeCode = AdjustmentImportValidationRowHelper.GetEmployeeCode(row);
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                continue;
            }

            if (!context.EmployeeLookup.ContainsKey(employeeCode))
            {
                result.IsValid = false;
                result.InvalidRowCount++;
                result.Issues.Add(new ImportValidationIssue
                {
                    RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                    EmployeeCode = employeeCode,
                    ComponentCode = AdjustmentImportValidationRowHelper.GetComponentCode(row),
                    Message = "Employee code is not part of the selected pay group."
                });
            }
        }

        if (result.Issues.Count > 0)
        {
            result.Errors.Add("One or more employee codes are not part of the selected pay group.");
        }

        return Task.FromResult(result);
    }
}
