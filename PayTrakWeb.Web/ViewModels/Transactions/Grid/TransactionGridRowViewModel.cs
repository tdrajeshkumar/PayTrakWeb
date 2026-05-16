namespace PayTrakWeb.Web.ViewModels.Transactions.Grid;

public sealed class TransactionGridRowViewModel
{
    public string RowId { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool IsDirty { get; set; }

    public Dictionary<string, TransactionGridCellViewModel> Cells { get; set; } = [];
}
