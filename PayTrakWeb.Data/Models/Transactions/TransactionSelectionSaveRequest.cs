namespace PayTrakWeb.Data.Models.Transactions;

public sealed class TransactionSelectionSaveRequest : TransactionSelectionLoadRequest
{
    public List<string> EmployeeCodes { get; set; } = [];
}
