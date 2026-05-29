namespace PayTrakWeb.Data.Models.Imports;

public sealed class ImportAuditEntry
{
    public long AuditId { get; set; }

    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public int WorkflowState { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ActionBy { get; set; } = string.Empty;

    public DateTime ActionOn { get; set; } = DateTime.UtcNow;

    public string? Details { get; set; }
}
