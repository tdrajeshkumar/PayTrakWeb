namespace PayTrakWeb.Web.ViewModels.Transactions.Grid;

public sealed class TransactionGridCellViewModel
{
    public string CellId { get; set; } = string.Empty;

    public string ColumnKey { get; set; } = string.Empty;

    public string RawValue { get; set; } = string.Empty;

    public string OriginalValue { get; set; } = string.Empty;

    public string DisplayValue { get; set; } = string.Empty;

    public bool IsDirty { get; set; }

    public List<string> ValidationErrors { get; set; } = [];
}
