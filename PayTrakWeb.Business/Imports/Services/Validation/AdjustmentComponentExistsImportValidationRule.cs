using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentComponentExistsImportValidationRule : IImportValidationRule
{
    public string RuleName => "ComponentExists";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 30;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var result = new ImportValidationResult
        {
            IsValid = true
        };

        for (var index = 0; index < context.Workbook.Rows.Count; index++)
        {
            var row = context.Workbook.Rows[index];
            var componentCode = AdjustmentImportValidationRowHelper.GetComponentCode(row);
            if (string.IsNullOrWhiteSpace(componentCode))
            {
                continue;
            }

            if (!context.AdjustmentComponentCatalog.Contains(componentCode))
            {
                result.IsValid = false;
                result.InvalidRowCount++;
                result.Issues.Add(new ImportValidationIssue
                {
                    RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                    EmployeeCode = AdjustmentImportValidationRowHelper.GetEmployeeCode(row),
                    ComponentCode = componentCode,
                    Message = "Component code does not exist in the adjustment component catalog."
                });
            }
        }

        if (result.Issues.Count > 0)
        {
            result.Errors.Add("One or more component codes do not exist in the adjustment component catalog.");
        }

        return Task.FromResult(result);
    }
}
