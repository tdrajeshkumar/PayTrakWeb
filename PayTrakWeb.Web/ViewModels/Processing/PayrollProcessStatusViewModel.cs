namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessStatusViewModel
{
    public int TimeId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public string StatusState { get; set; } = string.Empty;
    public string StatusMessage { get; set; } = string.Empty;
    public DateTime ObservedOnUtc { get; set; }
}
