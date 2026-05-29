namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionImportPreviewRequestDto
{
    public TransactionModuleType ModuleType { get; set; }

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }
}
