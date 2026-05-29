namespace PayTrakWeb.Business.Imports.Models;

public class ImportOperationContext
{
    public Guid OperationId { get; set; } = Guid.NewGuid();

    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public string WorkflowStep { get; set; } = string.Empty;

    public DateTime StartedOn { get; set; } = DateTime.UtcNow;

    public long DurationMs { get; set; }

    public long FileSizeBytes { get; set; }

    public int TotalRows { get; set; }

    public int ParsedRowCount { get; set; }

    public int ValidRows { get; set; }

    public int ValidatedRowCount { get; set; }

    public int InvalidRows { get; set; }

    public int DuplicateRows { get; set; }

    public int DuplicateRowCount { get; set; }

    public int CommittedRowCount { get; set; }

    public long ParseDurationMs { get; set; }

    public long ValidationDurationMs { get; set; }

    public long StageDurationMs { get; set; }

    public long CommitDurationMs { get; set; }

    public bool Success { get; set; }

    public string? FailureReason { get; set; }
}
