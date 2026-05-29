using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.LossOfPayLifecycle;

public sealed class LossOfPayLifecycleViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = string.Empty;

    public string WorkspaceKey { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string LifecycleNotice { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public LossOfPayLifecycleExecutionViewModel Execution { get; set; } = new();

    public IReadOnlyList<LossOfPayLifecycleRowViewModel> Rows { get; set; } = [];

    public string? ErrorMessage { get; set; }
}

public sealed class LossOfPayLifecycleExecutionViewModel
{
    public string ExecutionKey { get; set; } = string.Empty;

    public string Renderer { get; set; } = string.Empty;

    public string DistributionStrategy { get; set; } = string.Empty;

    public string SessionScope { get; set; } = string.Empty;

    public string ResolvedWageDateFrom { get; set; } = string.Empty;

    public string ResolvedWageDateTo { get; set; } = string.Empty;
}

public sealed class LossOfPayLifecycleRowViewModel
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string LeaveTypeName { get; set; } = string.Empty;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public decimal TotalDays { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string LifecycleStatus { get; set; } = string.Empty;

    public string WorkspaceUrl { get; set; } = string.Empty;
}
