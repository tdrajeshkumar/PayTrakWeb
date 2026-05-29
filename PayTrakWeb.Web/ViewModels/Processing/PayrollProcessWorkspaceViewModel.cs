using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessWorkspaceViewModel
{
    public string Section { get; set; } = "Processing";
    public string Title { get; set; } = "Payroll Process";
    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];
}
