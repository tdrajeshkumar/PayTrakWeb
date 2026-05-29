using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Models;

public class ImportSession
{
    public Guid SessionId { get; set; } = Guid.NewGuid();

    public string ImportType { get; set; } = string.Empty;

    public WorkflowFamily WorkflowFamily { get; set; }

    public ChangeMode ChangeMode { get; set; } = ChangeMode.Insert;

    public WorkspaceHostType WorkspaceHostType { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string UploadedBy { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public SessionScope SessionScope { get; set; } = SessionScope.User;

    public string? OwnershipKey { get; set; }

    public DateTime UploadedOn { get; set; } = DateTime.UtcNow;

    public DateTime LastUpdatedOn { get; set; } = DateTime.UtcNow;

    public ImportWorkflowState WorkflowState { get; set; } = ImportWorkflowState.Draft;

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
