namespace PayTrakWeb.Data.Models.Transactions;

public sealed class TransactionComponentRecord
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public int ComponentTypeId { get; set; }

    public int DisplayOrder { get; set; }

    public int DataTypeId { get; set; }
}
