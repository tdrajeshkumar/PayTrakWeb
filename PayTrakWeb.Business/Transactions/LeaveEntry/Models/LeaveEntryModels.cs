namespace PayTrakWeb.Business.Transactions.LeaveEntry.Models;

public sealed class LeaveEntryLookup
{
    public IReadOnlyList<LeaveTypeOption> LeaveTypes { get; set; } = [];
}

public sealed class LeaveTypeOption
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsLossOfPay => string.Equals(Code, "LOP", StringComparison.OrdinalIgnoreCase);
}

public sealed class LeaveEntryWorkspaceRequest
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int? LeaveTypeId { get; set; }
}

public sealed class LeaveEntrySaveRequest
{
    public int Id { get; set; }

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int LeaveTypeId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public decimal TotalDays { get; set; }

    public decimal Balance { get; set; }

    public DateTime? CompOffDate { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;
}

public sealed class LeaveEntryWorkspace
{
    public LeaveEntryLookup Lookup { get; set; } = new();

    public LeaveEntryPayGroupPeriod? PayGroupPeriod { get; set; }

    public LeaveEntryEmployee? Employee { get; set; }

    public IReadOnlyList<LeaveEntryRow> Rows { get; set; } = [];
}

public sealed class LeaveEntryPayGroupPeriod
{
    public int PayGroupId { get; set; }

    public string PayGroupName { get; set; } = string.Empty;

    public string PayGroupShortName { get; set; } = string.Empty;

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }
}

public sealed class LeaveEntryEmployee
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int PayGroupId { get; set; }
}

public sealed class LeaveEntryRow
{
    public int Id { get; set; }

    public LeaveEntryMode Mode { get; set; }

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

public sealed class LeaveEntrySaveResult
{
    public bool Success { get; set; }

    public int Id { get; set; }

    public LeaveEntryMode Mode { get; set; }

    public string Message { get; set; } = string.Empty;
}
