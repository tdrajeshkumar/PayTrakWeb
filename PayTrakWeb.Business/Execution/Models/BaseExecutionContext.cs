namespace PayTrakWeb.Business.Execution.Models;

public abstract class BaseExecutionContext
{
    public Dictionary<string, object> ContextData { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public SessionOwnershipContext Ownership { get; init; } = new();
}
