namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessJobViewModel
{
    public Guid JobId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? StartedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }
    public PayrollProcessStatusViewModel? LatestStatus { get; set; }
    public IReadOnlyList<PayrollProcessJobItemViewModel> Items { get; set; } = [];
    public PayrollProcessMetricsViewModel Metrics { get; set; } = new();
}
