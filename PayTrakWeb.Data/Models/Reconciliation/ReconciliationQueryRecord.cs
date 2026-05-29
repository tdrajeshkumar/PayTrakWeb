namespace PayTrakWeb.Data.Models.Reconciliation;

public sealed class ReconciliationQueryRecord
{
    public int WorkspaceType { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ComponentCode { get; set; }

    public decimal? VarianceThreshold { get; set; }

    public bool ExcludeZeroVariance { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }
}
