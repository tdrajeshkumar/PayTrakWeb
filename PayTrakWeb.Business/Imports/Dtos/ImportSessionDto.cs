using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Dtos;

public sealed class ImportSessionDto
{
    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public SessionScope SessionScope { get; set; }

    public string? OwnershipKey { get; set; }

    public WorkflowFamily WorkflowFamily { get; set; }

    public ChangeMode ChangeMode { get; set; }

    public WorkspaceHostType WorkspaceHostType { get; set; }

    public ImportWorkflowState WorkflowState { get; set; }

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public bool HasDuplicates { get; set; }

    public int? PayGroupId { get; set; }

    public DateTime? WageDateFrom { get; set; }

    public DateTime? WageDateTo { get; set; }

    public bool IsBackgroundExecutionEnabled { get; set; }

    public string? ProcessingNode { get; set; }

    public DateTime? ProcessingStartedOn { get; set; }
}
