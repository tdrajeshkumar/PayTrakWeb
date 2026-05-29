namespace PayTrakWeb.Data.Models.Processing;

public sealed class PayrollLaunchReadinessRecord
{
    public bool PayGroupExists { get; set; }
    public int PayGroupId { get; set; }
    public DateTime WageFromDate { get; set; }
    public DateTime WageToDate { get; set; }
    public int SelectedEmployeeCount { get; set; }
    public int ProcessedSelectionCount { get; set; }
    public bool CanAcquireGlobalLock { get; set; }
    public bool CanAcquirePayGroupLock { get; set; }
}
