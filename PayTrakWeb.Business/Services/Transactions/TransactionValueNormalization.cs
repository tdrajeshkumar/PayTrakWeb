using System.Globalization;

namespace PayTrakWeb.Business.Services.Transactions;

internal static class TransactionValueNormalization
{
    public static string NormalizeComparableValue(object? value)
    {
        var stringValue = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(stringValue))
        {
            return string.Empty;
        }

        if (decimal.TryParse(stringValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var decimalValue))
        {
            return decimalValue.ToString("0.############################", CultureInfo.InvariantCulture);
        }

        if (DateTime.TryParse(stringValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateValue))
        {
            return dateValue.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        return stringValue;
    }

    public static string? ToAuditValue(object? value)
    {
        var normalizedValue = NormalizeComparableValue(value);
        return string.IsNullOrWhiteSpace(normalizedValue) ? null : normalizedValue;
    }
}
