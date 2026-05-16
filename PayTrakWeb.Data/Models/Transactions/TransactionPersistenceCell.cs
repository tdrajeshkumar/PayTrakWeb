namespace PayTrakWeb.Data.Models.Transactions;

public sealed class TransactionPersistenceCell
{
    public string ColumnKey { get; set; } = string.Empty;

    public object? OriginalValue { get; set; }

    public object? CurrentValue { get; set; }
}
