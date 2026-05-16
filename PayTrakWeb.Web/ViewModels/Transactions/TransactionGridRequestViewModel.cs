namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionGridRequestViewModel
{
    public int ModuleType { get; set; }

    public int PayGroupId { get; set; }

    public int EntryMode { get; set; }

    public DateTime? WageFrom { get; set; }

    public DateTime? WageTo { get; set; }

    public List<string> EmployeeCodes { get; set; } = [];
}
