using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportExecutionContext : BaseExecutionContext
{
    public string WorkflowName { get; init; } = string.Empty;

    public WorkflowFamily? WorkflowFamily { get; init; }

    public ChangeMode ChangeMode { get; init; } = ChangeMode.Insert;

    public WorkspaceHostType? WorkspaceHostType { get; init; }
}
