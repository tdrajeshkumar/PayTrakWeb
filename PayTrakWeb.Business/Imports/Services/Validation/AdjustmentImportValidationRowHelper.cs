using System.Globalization;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Services.Validation;

internal static class AdjustmentImportValidationRowHelper
{
    public static string GetEmployeeCode(Dictionary<string, object?> row)
    {
        return GetText(row, "EmployeeCode", "EmpCode");
    }

    public static string GetComponentCode(Dictionary<string, object?> row)
    {
        return GetText(row, "ComponentCode");
    }

    public static string GetRemarks(Dictionary<string, object?> row)
    {
        return GetText(row, "Remarks");
    }

    public static decimal? GetAmount(Dictionary<string, object?> row)
    {
        if (!TryGetValue(row, "Amount", out var rawValue))
        {
            return null;
        }

        if (rawValue is decimal decimalValue)
        {
            return decimalValue;
        }

        var text = Convert.ToString(rawValue, CultureInfo.InvariantCulture)?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedValue)
            ? parsedValue
            : null;
    }

    public static string CreateRowKey(string employeeCode, string componentCode)
    {
        return $"{employeeCode.Trim().ToUpperInvariant()}|{componentCode.Trim().ToUpperInvariant()}";
    }

    public static int ResolveRowNumber(int zeroBasedIndex)
    {
        return zeroBasedIndex + 2;
    }

    private static string GetText(Dictionary<string, object?> row, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (TryGetValue(row, key, out var rawValue))
            {
                return Convert.ToString(rawValue, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static bool TryGetValue(Dictionary<string, object?> row, string key, out object? value)
    {
        return row.TryGetValue(key, out value);
    }
}
