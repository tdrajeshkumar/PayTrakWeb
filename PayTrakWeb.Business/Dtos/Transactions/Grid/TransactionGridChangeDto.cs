namespace PayTrakWeb.Business.Dtos.Transactions.Grid;

public sealed class TransactionGridChangeDto
{
    public string RowId { get; set; } = string.Empty;

    public string CellId { get; set; } = string.Empty;

    public string ColumnKey { get; set; } = string.Empty;

    public object? OriginalValue { get; set; }

    public object? NewValue { get; set; }
}
