namespace PayTrakWeb.Business.Dtos.Transactions.Grid;

public sealed class TransactionGridRowDto
{
    public string RowId { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool IsDirty { get; set; }

    public Dictionary<string, TransactionGridCellDto> Cells { get; set; } = [];
}
