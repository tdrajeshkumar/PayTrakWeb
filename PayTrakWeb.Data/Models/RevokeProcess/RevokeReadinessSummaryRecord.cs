namespace PayTrakWeb.Data.Models.RevokeProcess;

public sealed class RevokeReadinessSummaryRecord
{
    public bool PayGroupExists { get; set; }

    public string PayGroupName { get; set; } = string.Empty;

    public string PayGroupShortName { get; set; } = string.Empty;

    public DateTime WageFromDate { get; set; }

    public DateTime WageToDate { get; set; }

    public DateTime ReopenWageFromDate { get; set; }

    public DateTime ReopenWageToDate { get; set; }

    public DateTime FinancialYearStartDate { get; set; }

    public DateTime FinancialYearEndDate { get; set; }

    public int FinalPayrollRowCount { get; set; }

    public int FinalTaxRowCount { get; set; }

    public int TemporaryPayrollRowCount { get; set; }

    public int TemporaryTaxRowCount { get; set; }
}
