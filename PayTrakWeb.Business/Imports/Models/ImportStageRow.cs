namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportStageRow
{
    public Guid SessionId { get; set; }

    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal? Amount { get; set; }

    public string ValidationStatus { get; set; } = string.Empty;

    public string ValidationMessage { get; set; } = string.Empty;
}
