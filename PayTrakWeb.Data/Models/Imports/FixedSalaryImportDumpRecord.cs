namespace PayTrakWeb.Data.Models.Imports;

public sealed class FixedSalaryImportDumpRecord
{
    public long DumpId { get; set; }

    public Guid SessionId { get; set; }

    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal? Amount { get; set; }

    public string ValidationStatus { get; set; } = string.Empty;

    public string ValidationMessage { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
