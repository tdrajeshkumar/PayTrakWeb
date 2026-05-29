using System.Globalization;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

public sealed class AmountNumericImportValidationRule : IImportValidationRule
{
    public string RuleName => "AmountNumeric";

    public IReadOnlyCollection<string> SupportedImportTypes => [ImportTypes.FixedSalary];

    public int Order => 50;

    public Task<ImportValidationResult> ValidateAsync(ImportValidationContext context, CancellationToken cancellationToken = default)
    {
        var componentLookup = new HashSet<string>(context.ComponentCodes, StringComparer.OrdinalIgnoreCase);
        var invalidRows = 0;

        foreach (var row in context.Workbook.Rows)
        {
            foreach (var entry in row.Where(item => componentLookup.Contains(item.Key)))
            {
                var rawValue = Convert.ToString(entry.Value, CultureInfo.InvariantCulture)?.Trim();
                if (string.IsNullOrWhiteSpace(rawValue))
                {
                    continue;
                }

                if (!decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                {
                    invalidRows++;
                    break;
                }
            }
        }

        return Task.FromResult(new ImportValidationResult
        {
            IsValid = invalidRows == 0,
            InvalidRowCount = invalidRows,
            Errors = invalidRows > 0 ? ["One or more fixed salary amounts are not numeric."] : []
        });
    }
}
