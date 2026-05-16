namespace PayTrakWeb.Business.Dtos.Transactions.Save;

public sealed class TransactionSaveCellDto
{
    public string ColumnKey { get; set; } = string.Empty;

    public object? OriginalValue { get; set; }

    public object? CurrentValue { get; set; }
}
