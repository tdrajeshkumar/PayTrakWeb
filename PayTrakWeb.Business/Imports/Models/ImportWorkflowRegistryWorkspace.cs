namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportWorkflowRegistryWorkspace
{
    public WorkbookMetadata? Workbook { get; set; }

    public string LastWorkbookPath { get; set; } = string.Empty;

    public IReadOnlyList<ImportWorkflowDefinition> SavedDefinitions { get; set; } = [];

    public IReadOnlyList<ImportWorkflowDefinition> ProposedDefinitions { get; set; } = [];

    public IReadOnlyList<ImportWorkflowTargetDefinition> AvailableTargets { get; set; } = [];
}
