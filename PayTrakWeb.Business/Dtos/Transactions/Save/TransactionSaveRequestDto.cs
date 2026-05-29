namespace PayTrakWeb.Business.Dtos.Transactions.Save;

public sealed class TransactionSaveRequestDto
{
    public int ModuleType { get; set; }

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public Guid? ImportSessionId { get; set; }

    public Guid? ImportWorkbookVersionId { get; set; }

    public List<TransactionSaveRowDto> Rows { get; set; } = [];
}
