using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class ViewTaxDataViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "View Tax Data";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public int FinancialYear { get; set; }

    public string PayGroupDescription { get; set; } = string.Empty;

    public string WageDateFrom { get; set; } = string.Empty;

    public string WageDateTo { get; set; } = string.Empty;

    public bool ShowInactive { get; set; }

    public string SelectedEmployeeCode { get; set; } = string.Empty;

    public string LastCommand { get; set; } = string.Empty;

    public bool ContextLoaded { get; set; }

    public bool SharedGridLoaded { get; set; }

    public string? StatusMessage { get; set; }

    public string? WarningMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<ViewTaxDataEmployeeViewModel> Employees { get; set; } = [];

    public ViewTaxDataSharedGridViewModel? SharedGrid { get; set; }
}

public sealed class ViewTaxDataEmployeeViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class ViewTaxDataSharedGridViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public IReadOnlyList<ViewTaxDataSharedGridRowViewModel> Rows { get; set; } = [];
}

public sealed class ViewTaxDataSharedGridRowViewModel
{
    public string ShortName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
