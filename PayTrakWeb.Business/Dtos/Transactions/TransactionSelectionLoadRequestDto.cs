namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionSelectionLoadRequestDto
{
    public TransactionModuleType ModuleType { get; set; }

    public int PayGroupId { get; set; }
}
