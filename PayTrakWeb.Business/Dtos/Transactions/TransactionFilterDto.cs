namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionFilterDto
{
    public int PayGroupId { get; set; }

    public string? SearchText { get; set; }

    public TransactionEntryMode EntryMode { get; set; } = TransactionEntryMode.All;

    public DateTime? WageFrom { get; set; }

    public DateTime? WageTo { get; set; }
}
