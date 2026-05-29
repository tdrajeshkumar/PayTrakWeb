namespace PayTrakWeb.Business.Dtos.Transactions.Operations;

public sealed class TransactionSaveOperationContextDto
{
    public Guid OperationId { get; set; } = Guid.NewGuid();

    public string UserName { get; set; } = string.Empty;

    public DateTime StartedOn { get; set; } = DateTime.UtcNow;

    public int ModuleType { get; set; }

    public int PayGroupId { get; set; }

    public int RequestedRowCount { get; set; }

    public int SavedRowCount { get; set; }

    public long DurationMs { get; set; }

    public bool Success { get; set; }

    public string? FailureReason { get; set; }
}
