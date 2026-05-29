using PayTrakWeb.Business.Execution.Enums;

namespace PayTrakWeb.Business.Execution.Models;

public sealed class SessionOwnershipContext
{
    public string OwnerId { get; init; } = string.Empty;

    public SessionScope Scope { get; init; } = SessionScope.User;

    public string? OwnershipKey { get; init; }
}
