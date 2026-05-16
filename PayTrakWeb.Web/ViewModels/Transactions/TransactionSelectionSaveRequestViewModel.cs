namespace PayTrakWeb.Web.ViewModels.Transactions;

public sealed class TransactionSelectionSaveRequestViewModel
{
    public int ModuleType { get; set; }

    public int PayGroupId { get; set; }

    public List<string> EmployeeCodes { get; set; } = [];
}
