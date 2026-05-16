namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionEmployeeViewModel
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool IsSelected { get; set; }
}
