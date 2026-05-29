namespace PayTrakWeb.Business.Adjustments.Queries;

public sealed class AdjustmentLedgerSummary
{
    public int TotalRows { get; set; }

    public int ManualRows { get; set; }

    public int ImportRows { get; set; }

    public decimal ManualAmountTotal { get; set; }

    public decimal ImportAmountTotal { get; set; }
}
