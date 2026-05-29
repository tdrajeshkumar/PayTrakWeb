namespace PayTrakWeb.Data.Models.Reconciliation;

public sealed class ReconciliationQueryDiagnosticsRecord
{
    public int RawRows { get; set; }

    public int NormalizedRows { get; set; }

    public int ReturnedRows { get; set; }

    public long ExecutionMilliseconds { get; set; }
}
