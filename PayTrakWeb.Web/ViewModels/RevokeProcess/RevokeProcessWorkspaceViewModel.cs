using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.RevokeProcess;

public sealed class RevokeProcessWorkspaceViewModel
{
    public string Section { get; set; } = "Processing";

    public string Title { get; set; } = "Reopen Payroll Period";

    public RevokeProcessFilterViewModel Filter { get; set; } = new();

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public RevokeProcessValidationViewModel? Validation { get; set; }

    public RevokeProcessExecutionViewModel? Execution { get; set; }

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}
