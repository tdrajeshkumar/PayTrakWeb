namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportWorkflowDefinition
{
    public Guid Id { get; set; }

    public string SheetName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public string ModifiedBy { get; set; } = string.Empty;

    public DateTime ModifiedOnUtc { get; set; }
}
