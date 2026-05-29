using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Tax;

public sealed class TaxWorkspaceEmployeeViewModel
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class TaxTdsLocationViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;
}

public sealed class TaxEntryComponentValueViewModel
{
    public string ColumnKey { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public decimal DeclaredAmount { get; set; }

    public decimal ProofAmount { get; set; }
}

public sealed class TaxEntryWorkspaceViewModel
{
    public string Section { get; set; } = "TRANSACTIONS";

    public string Title { get; set; } = "Tax Entry";

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int FinancialYear { get; set; } = DateTime.Today.Month >= 4 ? DateTime.Today.Year : DateTime.Today.Year - 1;

    public string TdsLocation { get; set; } = string.Empty;

    public IReadOnlyList<int> FinancialYears { get; set; } = [];

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<TaxTdsLocationViewModel> TdsLocations { get; set; } = [];

    public IReadOnlyList<TaxEntryComponentValueViewModel> Components { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class TaxEntrySaveViewModel
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int FinancialYear { get; set; }

    public string TdsLocation { get; set; } = string.Empty;

    public List<TaxEntryComponentValueViewModel> Components { get; set; } = [];
}
