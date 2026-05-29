namespace PayTrakWeb.Business.Transactions.Tax.Models;

public sealed class TaxWorkspaceEmployee
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class TaxEntryComponentValue
{
    public string ColumnKey { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public decimal DeclaredAmount { get; set; }

    public decimal ProofAmount { get; set; }
}

public sealed class TaxTdsLocation
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;
}

public sealed class TaxEntryWorkspace
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int FinancialYear { get; set; }

    public string TdsLocation { get; set; } = string.Empty;

    public IReadOnlyList<TaxEntryComponentValue> Components { get; set; } = [];
}

public sealed class TaxEntrySaveRequest
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int FinancialYear { get; set; }

    public string TdsLocation { get; set; } = string.Empty;

    public IReadOnlyList<TaxEntryComponentValue> Components { get; set; } = [];
}
