using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Dtos;

public sealed class ImportSessionHealthDto
{
    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public ImportWorkflowState WorkflowState { get; set; }

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public bool HasDuplicates { get; set; }

    public bool CanResume { get; set; }

    public string CurrentOperation { get; set; } = string.Empty;

    public string? ProcessingNode { get; set; }

    public DateTime? ProcessingStartedOn { get; set; }

    public DateTime LastUpdatedOn { get; set; }
}
