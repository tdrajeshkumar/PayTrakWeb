namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessMetricsViewModel
{
    public int TotalPayGroups { get; set; }
    public int CompletedPayGroups { get; set; }
    public int FailedPayGroups { get; set; }
    public double DurationSeconds { get; set; }
}
