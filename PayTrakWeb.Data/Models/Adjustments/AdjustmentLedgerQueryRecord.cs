namespace PayTrakWeb.Data.Models.Adjustments;

public sealed class AdjustmentLedgerQueryRecord
{
    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public int ComponentTypeId { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ComponentCode { get; set; }

    public int? SourceTypeId { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }
}
