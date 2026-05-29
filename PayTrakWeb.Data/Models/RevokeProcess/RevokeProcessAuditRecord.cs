namespace PayTrakWeb.Data.Models.RevokeProcess;

public sealed class RevokeProcessAuditRecord
{
    public Guid OperationId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public DateTime CurrentWagePeriodStartDate { get; set; }

    public DateTime CurrentWagePeriodEndDate { get; set; }

    public DateTime ReopenedWagePeriodStartDate { get; set; }

    public DateTime ReopenedWagePeriodEndDate { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ActionBy { get; set; } = string.Empty;

    public string RevokeReason { get; set; } = string.Empty;

    public bool Success { get; set; }

    public string Details { get; set; } = string.Empty;

    public int FinalPayrollRowCount { get; set; }

    public int FinalTaxRowCount { get; set; }
}
