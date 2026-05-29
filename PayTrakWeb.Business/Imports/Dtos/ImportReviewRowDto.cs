namespace PayTrakWeb.Business.Imports.Dtos;

public class ImportReviewRowDto
{
    public int RowNumber { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public decimal? Amount { get; set; }

    public string ValidationStatus { get; set; } = string.Empty;

    public string ValidationMessage { get; set; } = string.Empty;

    public bool IsDuplicate { get; set; }
}
