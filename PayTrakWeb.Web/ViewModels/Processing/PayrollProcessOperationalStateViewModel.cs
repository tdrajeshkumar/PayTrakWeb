namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessOperationalStateViewModel
{
    public int PayGroupId { get; set; }
    public string PayGroupName { get; set; } = string.Empty;
    public string PayGroupShortName { get; set; } = string.Empty;
    public DateTime WageFromDate { get; set; }
    public DateTime WageToDate { get; set; }
    public int ActiveEmployeeCount { get; set; }
    public int SelectedEmployeeCount { get; set; }
    public int TemporaryPayrollRows { get; set; }
    public int TemporaryTaxRows { get; set; }
    public bool HasTemporaryPayroll { get; set; }
    public bool HasTemporaryTax { get; set; }
    public bool CanProcess { get; set; }
    public bool ProcessAlreadyRunning { get; set; }
    public PayrollProcessStatusViewModel? LatestStatus { get; set; }
}
