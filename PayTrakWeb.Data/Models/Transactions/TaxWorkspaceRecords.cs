namespace PayTrakWeb.Data.Models.Transactions;

public sealed class TaxEntryComponentRecord
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
}

public sealed class TdsLocationRecord
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;
}

public sealed class TaxEntryWorkspaceRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime FinancialYearFrom { get; set; }

    public DateTime FinancialYearTo { get; set; }

    public string TdsLocation { get; set; } = string.Empty;

    public Dictionary<string, decimal> DeclaredValues { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, decimal> ProofValues { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
