namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionPayGroupDetailViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;

    public string WageDateFrom { get; set; } = string.Empty;

    public string WageDateTo { get; set; } = string.Empty;
}
