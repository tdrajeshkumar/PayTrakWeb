using PayTrakWeb.Business.Execution.Operational.Models;

namespace PayTrakWeb.Business.Execution.Communication.Models;

public sealed class EmployeeCommunicationWorkspaceContext
{
    public OperationalContext Context { get; init; } = new();

    public OperationalExecutionDefinition Definition { get; init; } = new();

    public IReadOnlyList<EmployeeCommunicationRecipient> Recipients { get; init; } = [];
}
