namespace PayTrakWeb.Web.ViewModels.Reconciliation;

public sealed class ReconciliationDiagnosticsViewModel
{
    public int RawRows { get; set; }

    public int NormalizedRows { get; set; }

    public int ReturnedRows { get; set; }

    public long ExecutionMilliseconds { get; set; }
}
