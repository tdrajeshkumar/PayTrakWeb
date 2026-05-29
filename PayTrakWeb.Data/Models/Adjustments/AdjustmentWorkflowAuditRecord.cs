namespace PayTrakWeb.Data.Models.Adjustments;

public sealed class AdjustmentWorkflowAuditRecord
{
    public Guid OperationId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ActionBy { get; set; } = string.Empty;

    public string Details { get; set; } = string.Empty;
}
