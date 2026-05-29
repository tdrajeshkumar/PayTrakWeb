using PayTrakWeb.Business.Execution.Operational.Enums;

namespace PayTrakWeb.Business.Execution.Operational.Models;

public sealed class OperationalContextRequest
{
    public string WorkspaceName { get; init; } = string.Empty;

    public int? PayGroupId { get; init; }

    public DateTime? WageDateFrom { get; init; }

    public DateTime? WageDateTo { get; init; }

    public string? MonthCode { get; init; }

    public int? Year { get; init; }

    public OperationalExecutionMode ExecutionMode { get; init; } = OperationalExecutionMode.View;

    public string SelectionMode { get; init; } = "All";

    public IReadOnlyList<string> EmployeeCodes { get; init; } = Array.Empty<string>();

    public string ActiveState { get; init; } = "Active";

    public IReadOnlyDictionary<string, object> FilterCriteria { get; init; } =
        new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

    public string OwnerId { get; init; } = string.Empty;

    public string? OwnershipKey { get; init; }
}
