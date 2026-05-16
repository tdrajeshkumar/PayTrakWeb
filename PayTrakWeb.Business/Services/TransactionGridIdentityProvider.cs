using System.Text;
using PayTrakWeb.Business.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class TransactionGridIdentityProvider : ITransactionGridIdentityProvider
{
    public string CreateRowId(
        string moduleKey,
        int payGroupId,
        string employeeCode)
    {
        return BuildKey(moduleKey, payGroupId.ToString(), employeeCode);
    }

    public string CreateCellId(
        string rowId,
        string columnKey)
    {
        return BuildKey(rowId, columnKey);
    }

    private static string BuildKey(params string[] parts)
    {
        var builder = new StringBuilder();

        for (var index = 0; index < parts.Length; index++)
        {
            if (index > 0)
            {
                builder.Append('_');
            }

            builder.Append(Sanitize(parts[index]));
        }

        return builder.ToString();
    }

    private static string Sanitize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "NA";
        }

        var sanitized = new StringBuilder(value.Length);
        foreach (var character in value.Trim())
        {
            sanitized.Append(char.IsLetterOrDigit(character) ? char.ToUpperInvariant(character) : '_');
        }

        return sanitized.ToString();
    }
}
