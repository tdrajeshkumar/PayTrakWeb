namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollProcessMetrics
{
    public int TotalPayGroups { get; set; }
    public int CompletedPayGroups { get; set; }
    public int FailedPayGroups { get; set; }
    public TimeSpan Duration { get; set; }
}
