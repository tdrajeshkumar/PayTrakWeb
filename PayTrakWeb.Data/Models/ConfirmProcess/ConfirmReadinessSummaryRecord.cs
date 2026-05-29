namespace PayTrakWeb.Data.Models.ConfirmProcess;

public sealed class ConfirmReadinessSummaryRecord
{
    public bool PayGroupExists { get; set; }

    public string PayGroupName { get; set; } = string.Empty;

    public string PayGroupShortName { get; set; } = string.Empty;

    public DateTime WageFromDate { get; set; }

    public DateTime WageToDate { get; set; }

    public DateTime FinancialYearStartDate { get; set; }

    public DateTime FinancialYearEndDate { get; set; }

    public int ActiveEmployeeCount { get; set; }

    public int TemporaryPayrollRows { get; set; }

    public int TemporaryTaxRows { get; set; }

    public int ExistingFinalPayrollRows { get; set; }

    public int ExistingFinalTaxRows { get; set; }

    public int NotProcessedEmployeeCount { get; set; }
}
