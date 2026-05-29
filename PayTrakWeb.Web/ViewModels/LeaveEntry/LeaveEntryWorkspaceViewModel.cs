using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.LeaveEntry;

public sealed class LeaveEntryWorkspaceViewModel
{
    public string Section { get; set; } = "TRANSACTIONS";

    public string Title { get; set; } = "Leave Entry";

    public LeaveEntryFilterViewModel Filter { get; set; } = new();

    public LeaveEntryFormViewModel Form { get; set; } = new();

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<LeaveTypeOptionViewModel> LeaveTypes { get; set; } = [];

    public LeaveEntryPayGroupPeriodViewModel? PayGroupPeriod { get; set; }

    public LeaveEntryEmployeeViewModel? Employee { get; set; }

    public IReadOnlyList<LeaveEntryRowViewModel> Rows { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class LeaveEntryFilterViewModel
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int? LeaveTypeId { get; set; }
}

public sealed class LeaveEntryFormViewModel
{
    public int Id { get; set; }

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int LeaveTypeId { get; set; }

    public DateTime FromDate { get; set; } = DateTime.Today;

    public DateTime ToDate { get; set; } = DateTime.Today;

    public decimal TotalDays { get; set; } = 1;

    public decimal Balance { get; set; }

    public DateTime? CompOffDate { get; set; }

    public string Reason { get; set; } = string.Empty;
}

public sealed class LeaveTypeOptionViewModel
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsLossOfPay { get; set; }
}

public sealed class LeaveEntryPayGroupPeriodViewModel
{
    public string PayGroupName { get; set; } = string.Empty;

    public string PayGroupShortName { get; set; } = string.Empty;

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }
}

public sealed class LeaveEntryEmployeeViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class LeaveEntryRowViewModel
{
    public int Id { get; set; }

    public string Mode { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string LeaveTypeCode { get; set; } = string.Empty;

    public string LeaveTypeName { get; set; } = string.Empty;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public decimal TotalDays { get; set; }

    public string Reason { get; set; } = string.Empty;

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }
}
