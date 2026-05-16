namespace PayTrakWeb.Business.Dtos.Transactions.Grid;

public sealed class TransactionGridCellDto
{
    public string CellId { get; set; } = string.Empty;

    public string ColumnKey { get; set; } = string.Empty;

    public object? Value { get; set; }

    public object? OriginalValue { get; set; }

    public string DisplayValue { get; set; } = string.Empty;

    public bool IsDirty { get; set; }

    public List<string> ValidationErrors { get; set; } = [];
}
