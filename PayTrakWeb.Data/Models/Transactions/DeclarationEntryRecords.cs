namespace PayTrakWeb.Data.Models.Transactions;

public sealed class DeclarationEmployeeRecord
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class LicDetailRecord
{
    public long Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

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

    public bool IsDeleted { get; set; }
}

public sealed class RentReceiptRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public int FinancialYear { get; set; }

    public Dictionary<string, decimal> Declared { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, decimal> Proof { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
