namespace PayTrakWeb.Data.Models.Reconciliation;

public sealed class ReconciliationVarianceRowRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string? ComponentCode { get; set; }

    public string? ComponentName { get; set; }

    public decimal PreviousAmount { get; set; }

    public decimal CurrentAmount { get; set; }

    public decimal VarianceAmount { get; set; }

    public decimal VariancePercent { get; set; }

    public string? VarianceReason { get; set; }

    public bool HasAdjustmentImpact { get; set; }
}
