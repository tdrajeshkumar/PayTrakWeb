using System.Globalization;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentAmountNumericImportValidationRule : IImportValidationRule
{
    public string RuleName => "AmountNumeric";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 50;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var result = new ImportValidationResult
        {
            IsValid = true
        };

        for (var index = 0; index < context.Workbook.Rows.Count; index++)
        {
            var row = context.Workbook.Rows[index];
            if (!row.TryGetValue("Amount", out var rawValue))
            {
                continue;
            }

            var text = Convert.ToString(rawValue, CultureInfo.InvariantCulture)?.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            if (!decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                result.IsValid = false;
                result.InvalidRowCount++;
                result.Issues.Add(new ImportValidationIssue
                {
                    RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                    EmployeeCode = AdjustmentImportValidationRowHelper.GetEmployeeCode(row),
                    ComponentCode = AdjustmentImportValidationRowHelper.GetComponentCode(row),
                    Message = "Amount must be a valid numeric value."
                });
            }
        }

        if (result.Issues.Count > 0)
        {
            result.Errors.Add("One or more adjustment amounts are not numeric.");
        }

        return Task.FromResult(result);
    }
}
