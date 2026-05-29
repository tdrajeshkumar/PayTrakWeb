using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Execution.Operational.Enums;

namespace PayTrakWeb.Business.Execution.Operational.Models;

public sealed class OperationalExecutionDefinition : BaseExecutionDefinition
{
    public string WorkspaceName { get; init; } = string.Empty;

    public OperationalExecutionMode ExecutionMode { get; init; }

    public string Renderer { get; init; } = string.Empty;

    public string DistributionStrategy { get; init; } = string.Empty;

    public string ExportStrategy { get; init; } = string.Empty;
}
