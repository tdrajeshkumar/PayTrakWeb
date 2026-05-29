using PayTrakWeb.Business.Reconciliation.Models;

namespace PayTrakWeb.Business.Reconciliation.Queries;

public sealed class ReconciliationQuery
{
    public ReconciliationWorkspaceType WorkspaceType { get; set; }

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
