namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionFilterViewModel
{
    public int PayGroupId { get; set; }

    public string? SearchText { get; set; }

    public int EntryMode { get; set; }

    public DateTime? WageFrom { get; set; }

    public DateTime? WageTo { get; set; }
}
