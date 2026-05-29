namespace PayTrakWeb.Data.Models.Imports;

public sealed class ImportWorkflowDefinitionRecord
{
    public Guid Id { get; set; }

    public string SheetName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;

    public bool IsEnabled { get; set; }

    public string ModifiedBy { get; set; } = string.Empty;

    public DateTime ModifiedOnUtc { get; set; }
}
