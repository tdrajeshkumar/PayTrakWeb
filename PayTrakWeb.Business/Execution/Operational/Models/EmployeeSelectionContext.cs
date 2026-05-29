namespace PayTrakWeb.Business.Execution.Operational.Models;

public sealed class EmployeeSelectionContext
{
    public string SelectionMode { get; init; } = string.Empty;

    public IReadOnlyList<string> EmployeeCodes { get; init; } = Array.Empty<string>();

    public string ActiveState { get; init; } = string.Empty;

    public IReadOnlyDictionary<string, object> FilterCriteria { get; init; } =
        new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
}
