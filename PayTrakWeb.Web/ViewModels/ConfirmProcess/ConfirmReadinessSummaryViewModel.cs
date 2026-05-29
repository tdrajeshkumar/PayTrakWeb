namespace PayTrakWeb.Web.ViewModels.ConfirmProcess;

public sealed class ConfirmReadinessSummaryViewModel
{
    public bool HasTemporaryPayroll { get; set; }

    public bool HasTemporaryTax { get; set; }

    public bool HasReconciliationData { get; set; }

    public int GrossVarianceCount { get; set; }

    public int ComponentVarianceCount { get; set; }

    public int TaxVarianceCount { get; set; }

    public bool WagePeriodMatches { get; set; }

    public DateTime WageFromDate { get; set; }

    public DateTime WageToDate { get; set; }

    public DateTime FinancialYearStartDate { get; set; }

    public DateTime FinancialYearEndDate { get; set; }

    public string PayGroupName { get; set; } = string.Empty;

    public string PayGroupShortName { get; set; } = string.Empty;

    public int ActiveEmployeeCount { get; set; }

    public int TemporaryPayrollRows { get; set; }

    public int TemporaryTaxRows { get; set; }

    public int ExistingFinalPayrollRows { get; set; }

    public int ExistingFinalTaxRows { get; set; }

    public int NotProcessedEmployeeCount { get; set; }
}
