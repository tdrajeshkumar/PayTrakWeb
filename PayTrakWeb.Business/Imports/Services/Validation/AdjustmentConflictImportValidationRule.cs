using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentConflictImportValidationRule : IImportValidationRule
{
    private const decimal MaxAmountThreshold = 10000000m;

    public string RuleName => "ConflictValidation";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 80;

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
            var componentCode = AdjustmentImportValidationRowHelper.GetComponentCode(row);
            var amount = AdjustmentImportValidationRowHelper.GetAmount(row);

            if (amount.HasValue && decimal.Abs(amount.Value) > MaxAmountThreshold)
            {
                result.IsValid = false;
                result.InvalidRowCount++;
                result.Issues.Add(new ImportValidationIssue
                {
                    RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                    EmployeeCode = employeeCode,
                    ComponentCode = componentCode,
                    Message = $"Amount exceeds the configured threshold of {MaxAmountThreshold:0.####}."
                });
            }

            if (string.IsNullOrWhiteSpace(employeeCode) || string.IsNullOrWhiteSpace(componentCode) || !amount.HasValue)
            {
                continue;
            }

            var key = AdjustmentImportValidationRowHelper.CreateRowKey(employeeCode, componentCode);
            if (!context.ExistingAdjustmentAmounts.TryGetValue(key, out var existingAmount))
            {
                continue;
            }

            if (existingAmount == amount.Value)
            {
                result.IsValid = false;
                result.InvalidRowCount++;
                result.DuplicateRowCount++;
                result.Issues.Add(new ImportValidationIssue
                {
                    RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                    EmployeeCode = employeeCode,
                    ComponentCode = componentCode,
                    Message = "An identical adjustment is already committed for the selected period."
                });

                continue;
            }

            result.IsValid = false;
            result.InvalidRowCount++;
            result.Issues.Add(new ImportValidationIssue
            {
                RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                EmployeeCode = employeeCode,
                ComponentCode = componentCode,
                Message = "A different adjustment amount is already committed for this employee, component, and period."
            });
        }

        if (result.Issues.Count > 0)
        {
            result.Errors.Add("Committed adjustment conflicts were detected for one or more rows.");
        }

        return Task.FromResult(result);
    }
}
