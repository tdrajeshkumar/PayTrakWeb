using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentNegativeAllowedImportValidationRule : IImportValidationRule
{
    public string RuleName => "NegativeAllowed";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 60;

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
            var amount = AdjustmentImportValidationRowHelper.GetAmount(row);
            if (!amount.HasValue || amount.Value >= 0)
            {
                continue;
            }

            if (context.AdjustmentAllowedComponents.TryGetValue(componentCode, out var component) && component.AllowNegative)
            {
                continue;
            }

            result.IsValid = false;
            result.InvalidRowCount++;
            result.Issues.Add(new ImportValidationIssue
            {
                RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                EmployeeCode = AdjustmentImportValidationRowHelper.GetEmployeeCode(row),
                ComponentCode = componentCode,
                Message = "Negative amounts are not allowed for this component."
            });
        }

        if (result.Issues.Count > 0)
        {
            result.Errors.Add("One or more rows contain negative amounts that are not allowed.");
        }

        return Task.FromResult(result);
    }
}
