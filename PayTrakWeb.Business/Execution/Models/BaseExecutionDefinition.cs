using PayTrakWeb.Business.Execution.Enums;

namespace PayTrakWeb.Business.Execution.Models;

public abstract class BaseExecutionDefinition
{
    public string ExecutionKey { get; init; } = string.Empty;

    public SessionScope SessionScope { get; init; } = SessionScope.User;
}
