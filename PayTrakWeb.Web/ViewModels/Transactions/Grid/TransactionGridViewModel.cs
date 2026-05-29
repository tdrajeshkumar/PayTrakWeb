namespace PayTrakWeb.Web.ViewModels.Transactions.Grid;

public sealed class TransactionGridViewModel
{
    public List<TransactionGridColumnViewModel> Columns { get; set; } = [];

    public List<TransactionGridRowViewModel> Rows { get; set; } = [];

    public int TotalRows { get; set; }

    public bool HasDirtyRows { get; set; }

    public int DirtyRowCount { get; set; }

    public bool SupportsInlineEditing { get; set; }
}
