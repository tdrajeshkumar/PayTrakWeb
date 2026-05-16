namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionSelectionSaveRequestDto
{
    public TransactionModuleType ModuleType { get; set; }

    public int PayGroupId { get; set; }

    public List<string> EmployeeCodes { get; set; } = [];
}
