namespace PayTrakWeb.Web.ViewModels.Reconciliation;

public sealed class ReconciliationFilterViewModel
{
    public string WorkspaceKey { get; set; } = "gross-variance";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string? EmployeeCode { get; set; }

    public string? ComponentCode { get; set; }

    public decimal? VarianceThreshold { get; set; }

    public bool? ExcludeZeroVariance { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}
