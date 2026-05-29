namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollProcessJobSnapshot
{
    public Guid JobId { get; set; }
    public string Status { get; set; } = "Queued";
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? StartedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }
    public ProcessStatusSnapshot? LatestStatus { get; set; }
    public IReadOnlyList<PayrollProcessJobItemSnapshot> Items { get; set; } = [];
    public PayrollProcessMetrics Metrics { get; set; } = new();
}
