namespace PayTrakWeb.Business.Dtos.Transactions.Grid;

public sealed class TransactionGridResultDto
{
    public List<TransactionGridColumnDto> Columns { get; set; } = [];

    public List<TransactionGridRowDto> Rows { get; set; } = [];

    public int TotalRows { get; set; }

    public bool HasDirtyRows { get; set; }

    public int DirtyRowCount { get; set; }
}
