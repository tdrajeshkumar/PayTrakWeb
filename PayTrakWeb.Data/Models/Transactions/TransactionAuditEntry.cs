namespace PayTrakWeb.Data.Models.Transactions;

public sealed class TransactionAuditEntry
{
    public Guid AuditId { get; set; } = Guid.NewGuid();

    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public string ColumnKey { get; set; } = string.Empty;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string ChangedBy { get; set; } = string.Empty;

    public DateTime ChangedOn { get; set; } = DateTime.UtcNow;

    public string ModuleName { get; set; } = string.Empty;
}
