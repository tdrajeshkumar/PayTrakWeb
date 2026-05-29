using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Execution.Operational.Enums;

namespace PayTrakWeb.Business.Execution.Operational.Models;

public sealed class OperationalContext : BaseExecutionContext
{
    public string WorkspaceName { get; init; } = string.Empty;

    public int? PayGroupId { get; init; }

    public WagePeriodContext WagePeriod { get; init; } = new();

    public EmployeeSelectionContext EmployeeSelection { get; init; } = new();

    public OperationalExecutionMode ExecutionMode { get; init; } = OperationalExecutionMode.View;
}
