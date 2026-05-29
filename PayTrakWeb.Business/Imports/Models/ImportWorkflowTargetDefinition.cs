namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportWorkflowTargetDefinition
{
    public string WorkflowName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;
}
