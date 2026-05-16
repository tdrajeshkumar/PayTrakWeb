namespace PayTrakWeb.Web.ViewModels.Transactions.Grid;

public sealed class TransactionGridColumnViewModel
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public string DataType { get; set; } = string.Empty;

    public bool IsEditable { get; set; }

    public int DisplayOrder { get; set; }

    public int Width { get; set; }

    public string ComponentCode { get; set; } = string.Empty;

    public int ComponentTypeId { get; set; }

    public bool IsFrozen { get; set; }

    public bool IsSystemColumn { get; set; }

    public string EditorType { get; set; } = "text";

    public bool IsRequired { get; set; }

    public int DecimalPrecision { get; set; }

    public decimal? MinValue { get; set; }

    public decimal? MaxValue { get; set; }
}
