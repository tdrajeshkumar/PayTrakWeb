namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessJobItemViewModel
{
    public int PayGroupId { get; set; }
    public string PayGroupName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime? StartedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }
    public int TemporaryPayrollRows { get; set; }
    public int TemporaryTaxRows { get; set; }
}
