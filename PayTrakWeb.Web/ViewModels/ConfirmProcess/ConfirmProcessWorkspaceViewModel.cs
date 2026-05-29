using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.ConfirmProcess;

public sealed class ConfirmProcessWorkspaceViewModel
{
    public string Section { get; set; } = "Processing";

    public string Title { get; set; } = "Confirm Process";

    public ConfirmProcessFilterViewModel Filter { get; set; } = new();

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public ConfirmProcessValidationViewModel? Validation { get; set; }

    public ConfirmProcessExecutionViewModel? Execution { get; set; }

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}
