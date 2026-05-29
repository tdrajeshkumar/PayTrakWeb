namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollProcessJobItemSnapshot
{
    public int PayGroupId { get; set; }
    public string PayGroupName { get; set; } = string.Empty;
    public string Status { get; set; } = "Queued";
    public string Message { get; set; } = string.Empty;
    public DateTime? StartedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }
    public int TemporaryPayrollRows { get; set; }
    public int TemporaryTaxRows { get; set; }
}
