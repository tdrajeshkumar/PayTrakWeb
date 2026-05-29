namespace PayTrakWeb.Data.Models.Adjustments;

public sealed class AdjustmentEmployeeHistoryQueryRecord
{
    public int PayGroupId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public int ComponentTypeId { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 25;
}
