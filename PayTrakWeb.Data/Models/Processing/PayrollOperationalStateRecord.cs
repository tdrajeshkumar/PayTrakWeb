namespace PayTrakWeb.Data.Models.Processing;

public sealed class PayrollOperationalStateRecord
{
    public bool PayGroupExists { get; set; }
    public int PayGroupId { get; set; }
    public string PayGroupName { get; set; } = string.Empty;
    public string PayGroupShortName { get; set; } = string.Empty;
    public DateTime WageFromDate { get; set; }
    public DateTime WageToDate { get; set; }
    public int ActiveEmployeeCount { get; set; }
    public int SelectedEmployeeCount { get; set; }
    public int TemporaryPayrollRows { get; set; }
    public int TemporaryTaxRows { get; set; }
}
