namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionEmployeeDto
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool IsSelected { get; set; }
}
