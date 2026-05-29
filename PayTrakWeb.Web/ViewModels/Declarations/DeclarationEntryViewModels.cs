using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Declarations;

public sealed class DeclarationEmployeeViewModel
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class LicDetailsWorkspaceViewModel
{
    public string Section { get; set; } = "TRANSACTIONS";

    public string Title { get; set; } = "LIC Details";

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<LicDetailRowViewModel> Rows { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class LicDetailsSaveViewModel
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public List<LicDetailRowViewModel> Rows { get; set; } = [];
}

public sealed class LicDetailRowViewModel
{
    public long Id { get; set; }

    public string PolicyNumber { get; set; } = string.Empty;

    public DateTime? CommencementDate { get; set; }

    public DateTime? MaturityDate { get; set; }

    public decimal PremiumAmount { get; set; }

    public decimal SumAssuredValue { get; set; }

    public bool Monthly { get; set; }

    public bool Quarterly { get; set; }

    public bool HalfYearly { get; set; }

    public bool Yearly { get; set; }

    public bool IsProcessed { get; set; }
}

public sealed class RentReceiptWorkspaceViewModel
{
    public string Section { get; set; } = "TRANSACTIONS";

    public string Title { get; set; } = "Rent Receipt";

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int FinancialYear { get; set; } = DateTime.Today.Month >= 4 ? DateTime.Today.Year : DateTime.Today.Year - 1;

    public IReadOnlyList<int> FinancialYears { get; set; } = [];

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public Dictionary<string, decimal> Declared { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, decimal> Proof { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class RentReceiptSaveViewModel
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int FinancialYear { get; set; }

    public Dictionary<string, decimal> Declared { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, decimal> Proof { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
