namespace PayTrakWeb.Data.Models.Transactions;

public sealed class LeaveEntryLookupRecord
{
    public IReadOnlyList<LeaveTypeRecord> LeaveTypes { get; set; } = [];
}

public sealed class LeaveTypeRecord
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}

public sealed class LeaveEntryPayGroupPeriodRecord
{
    public bool Exists { get; set; }

    public int PayGroupId { get; set; }

    public string PayGroupName { get; set; } = string.Empty;

    public string PayGroupShortName { get; set; } = string.Empty;

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }
}

public sealed class LeaveEntryEmployeeRecord
{
    public bool Exists { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public int PayGroupId { get; set; }
}

public sealed class LeaveEntrySaveRecord
{
    public int Id { get; set; }

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int LeaveTypeId { get; set; }

    public string LeaveTypeCode { get; set; } = string.Empty;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public decimal TotalDays { get; set; }

    public string Reason { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public DateTime? CompOffDate { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public string UserName { get; set; } = string.Empty;
}

public sealed class LeaveEntryRowRecord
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

public sealed class LeaveEntryAuditRecord
{
    public Guid OperationId { get; set; } = Guid.NewGuid();

    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int LeaveTypeId { get; set; }

    public string LeaveTypeCode { get; set; } = string.Empty;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public decimal TotalDays { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string ActionBy { get; set; } = string.Empty;

    public bool Success { get; set; }

    public string Details { get; set; } = string.Empty;
}
