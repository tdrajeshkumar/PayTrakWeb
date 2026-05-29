using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Business.Execution.Operational.Models;

public sealed class OperationalContextResolutionResult
{
    public OperationalContext Context { get; init; } = new();

    public OperationalExecutionDefinition Definition { get; init; } = new();

    public PayGroupDto? PayGroup { get; init; }
}
