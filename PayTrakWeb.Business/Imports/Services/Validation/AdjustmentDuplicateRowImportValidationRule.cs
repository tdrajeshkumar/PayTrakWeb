using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AdjustmentDuplicateRowImportValidationRule : IImportValidationRule
{
    public string RuleName => "DuplicateRow";

    public IReadOnlyCollection<string> SupportedImportTypes =>
    [
        ImportTypes.AdjustmentEarning,
        ImportTypes.AdjustmentDeduction,
        ImportTypes.AdjustmentOthers
    ];

    public int Order => 70;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var rows = context.Workbook.Rows
            .Select((row, index) => new
            {
                Row = row,
                RowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index),
                EmployeeCode = AdjustmentImportValidationRowHelper.GetEmployeeCode(row),
                ComponentCode = AdjustmentImportValidationRowHelper.GetComponentCode(row)
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.EmployeeCode) && !string.IsNullOrWhiteSpace(item.ComponentCode))
            .ToList();

        var duplicateGroups = rows
            .GroupBy(item => AdjustmentImportValidationRowHelper.CreateRowKey(item.EmployeeCode, item.ComponentCode), StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .ToList();

        var result = new ImportValidationResult
        {
            IsValid = duplicateGroups.Count == 0
        };

        foreach (var group in duplicateGroups)
        {
            foreach (var item in group)
            {
                result.InvalidRowCount++;
                result.DuplicateRowCount++;
                result.Issues.Add(new ImportValidationIssue
                {
                    RowNumber = item.RowNumber,
                    EmployeeCode = item.EmployeeCode,
                    ComponentCode = item.ComponentCode,
                    Message = "Duplicate employee/component rows are not allowed within the same import session."
                });
            }
        }

        if (result.Issues.Count > 0)
        {
            result.Errors.Add("Duplicate employee/component rows were found in the uploaded workbook.");
        }

        return Task.FromResult(result);
    }
}
