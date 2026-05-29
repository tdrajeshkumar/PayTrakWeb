namespace PayTrakWeb.Business.Reconciliation.Models;

public sealed class ReconciliationQueryDiagnostics
{
    public int RawRows { get; set; }

    public int NormalizedRows { get; set; }

    public int ReturnedRows { get; set; }

    public long ExecutionMilliseconds { get; set; }
}
