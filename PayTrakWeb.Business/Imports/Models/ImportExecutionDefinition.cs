using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportExecutionDefinition : BaseExecutionDefinition
{
    public string WorkflowName { get; init; } = string.Empty;

    public WorkflowFamily WorkflowFamily { get; init; }

    public ChangeMode ChangeMode { get; init; }

    public string ValidationProfile { get; init; } = string.Empty;

    public string CommitStrategy { get; init; } = string.Empty;

    public string? SchemaBuilder { get; init; }

    public WorkspaceHostType WorkspaceHostType { get; init; }
}
