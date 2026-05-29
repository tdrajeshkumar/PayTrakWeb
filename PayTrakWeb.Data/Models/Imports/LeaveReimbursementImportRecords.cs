namespace PayTrakWeb.Data.Models.Imports;

public sealed class ImportLookupItemRecord
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}

public sealed class LeaveBalanceImportRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public int LeaveTypeId { get; set; }

    public decimal OpeningBalance { get; set; }

    public decimal AvailedLeave { get; set; }

    public decimal LeaveAdjustment { get; set; }

    public decimal LeaveTaken { get; set; }

    public decimal ClosingBalance { get; set; }

    public string ImportFileName { get; set; } = string.Empty;
}

public sealed class ReimbursementEligibilityImportRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public int ReimbursementTypeId { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public decimal AnnualEligibility { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime? PayDate { get; set; }
}

public sealed class ReimbursementClaimImportRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public int ReimbursementTypeId { get; set; }

    public decimal BillSubmittedAmount { get; set; }

    public decimal ApprovedAmount { get; set; }

    public decimal RejectedAmount { get; set; }

    public string RejectReason { get; set; } = string.Empty;

    public DateTime? PayDate { get; set; }

    public bool IsClosed { get; set; }
}

public sealed class PreviousYearBalanceImportRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public int ReimbursementTypeId { get; set; }

    public decimal PreviousYearBalance { get; set; }

    public DateTime FinancialYearStart { get; set; }

    public DateTime FinancialYearEnd { get; set; }

    public DateTime? PayDate { get; set; }
}
