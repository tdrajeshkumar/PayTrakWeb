namespace PayTrakWeb.Data.Models.Adjustments;

public sealed class AdjustmentLedgerSummaryRecord
{
    public int TotalRows { get; set; }

    public int ManualRows { get; set; }

    public int ImportRows { get; set; }

    public decimal ManualAmountTotal { get; set; }

    public decimal ImportAmountTotal { get; set; }
}
