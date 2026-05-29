namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;

internal static class LeaveReimbursementImportFieldSets
{
    public static readonly HashSet<string> SupportedHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "EmpCode",
        "LEAVE_TYPE",
        "LeaveTypeId",
        "CoffDate",
        "CompOffDate",
        "FromDate",
        "ToDate",
        "TotalDays",
        "Balance",
        "ReasonForLeave",
        "Reason",
        "OPBAL",
        "AVAILED_LEAVE",
        "LEAVE_ADJUSTMENT",
        "LEAVE_TAKEN",
        "CLBAL",
        "CURRENT_MONTH_CREDIT",
        "TOTAL_LEAVE_ELIGIBLE",
        "ReimbursementType",
        "ReimbursementTypeId",
        "Effective_From",
        "Annual_Eligibility",
        "BillSubmittedAmount",
        "ApprovedAmount",
        "RejectedAmount",
        "RejectReason",
        "PayDate",
        "IsClosed",
        "PrevYearBalance",
        "FYStartDate",
        "FYEndDate"
    };

    public static string ResolveLeaveTypeHeader(IReadOnlyDictionary<string, string> fields)
    {
        return fields.ContainsKey("LEAVE_TYPE") ? "LEAVE_TYPE" : "LeaveTypeId";
    }

    public static string ResolveCompOffHeader(IReadOnlyDictionary<string, string> fields)
    {
        return fields.ContainsKey("CompOffDate") ? "CompOffDate" : "CoffDate";
    }

    public static string ResolveReasonHeader(IReadOnlyDictionary<string, string> fields)
    {
        return fields.ContainsKey("Reason") ? "Reason" : "ReasonForLeave";
    }
}
