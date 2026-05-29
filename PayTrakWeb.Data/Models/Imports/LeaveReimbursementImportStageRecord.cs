namespace PayTrakWeb.Data.Models.Imports;

public sealed class LeaveReimbursementImportStageRecord
{
    public Guid SessionId { get; set; }

    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ValidationStatus { get; set; } = string.Empty;

    public string ValidationMessage { get; set; } = string.Empty;

    public bool IsDuplicate { get; set; }

    public string PayloadJson { get; set; } = "{}";
}
