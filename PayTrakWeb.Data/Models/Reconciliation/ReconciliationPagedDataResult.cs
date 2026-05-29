namespace PayTrakWeb.Data.Models.Reconciliation;

public sealed class ReconciliationPagedDataResult<T>
{
    public IReadOnlyList<T> Rows { get; set; } = [];

    public int TotalRows { get; set; }

    public ReconciliationQueryDiagnosticsRecord Diagnostics { get; set; } = new();
}
