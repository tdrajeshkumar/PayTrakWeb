namespace PayTrakWeb.Data.Models.Transactions;

public sealed class TransactionEmployeeRecord
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool IsSelected { get; set; }
}
