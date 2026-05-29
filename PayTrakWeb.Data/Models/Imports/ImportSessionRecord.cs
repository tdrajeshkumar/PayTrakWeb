namespace PayTrakWeb.Data.Models.Imports;

public sealed class ImportSessionRecord
{
    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public int WorkflowFamily { get; set; }

    public int ChangeMode { get; set; }

    public int WorkspaceHostType { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string UploadedBy { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public int SessionScope { get; set; }

    public string? OwnershipKey { get; set; }

    public DateTime UploadedOn { get; set; }

    public DateTime LastUpdatedOn { get; set; }

    public int WorkflowState { get; set; }

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public bool HasDuplicates { get; set; }

    public int? PayGroupId { get; set; }

    public DateTime? WageDateFrom { get; set; }

    public DateTime? WageDateTo { get; set; }

    public string StoredFileName { get; set; } = string.Empty;

    public string StoredFilePath { get; set; } = string.Empty;

    public bool IsBackgroundExecutionEnabled { get; set; }

    public string? ProcessingNode { get; set; }

    public DateTime? ProcessingStartedOn { get; set; }
}
