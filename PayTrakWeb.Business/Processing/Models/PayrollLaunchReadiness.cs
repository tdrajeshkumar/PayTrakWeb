namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollLaunchReadiness
{
    public bool CanLaunch { get; set; }
    public string BlockingReason { get; set; } = string.Empty;
    public bool HasProcessedSelections { get; set; }
    public int PayGroupId { get; set; }
    public DateTime WageFromDate { get; set; }
    public DateTime WageToDate { get; set; }
    public int SelectedEmployeeCount { get; set; }
}
