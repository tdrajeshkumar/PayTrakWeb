namespace PayTrakWeb.Data.Models.ConfirmProcess;

public sealed class ConfirmProcessAuditRecord
{
    public Guid OperationId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public DateTime WagePeriodStartDate { get; set; }

    public DateTime WagePeriodEndDate { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ActionBy { get; set; } = string.Empty;

    public bool Success { get; set; }

    public string Details { get; set; } = string.Empty;

    public int GrossVarianceCount { get; set; }

    public int ComponentVarianceCount { get; set; }

    public int TaxVarianceCount { get; set; }
}
