namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportValidationIssue
{
    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
