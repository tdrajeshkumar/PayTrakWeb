using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class ViewSalaryDataViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "View Salary Data";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string PayGroupDescription { get; set; } = string.Empty;

    public string WageDateFrom { get; set; } = string.Empty;

    public string WageDateTo { get; set; } = string.Empty;

    public string ComponentType { get; set; } = "all";

    public string CalculationType { get; set; } = "all";

    public string EntryType { get; set; } = "all";

    public string SelectedEmployeeCode { get; set; } = string.Empty;

    public string LastCommand { get; set; } = string.Empty;

    public bool ContextLoaded { get; set; }

    public bool SharedGridLoaded { get; set; }

    public string? StatusMessage { get; set; }

    public string? WarningMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<ViewSalaryDataOptionViewModel> ComponentTypeOptions { get; set; } = [];

    public IReadOnlyList<ViewSalaryDataOptionViewModel> CalculationTypeOptions { get; set; } = [];

    public IReadOnlyList<ViewSalaryDataEmployeeViewModel> Employees { get; set; } = [];

    public IReadOnlyList<ViewSalaryDataViewerViewModel> ViewerOptions { get; set; } = [];

    public ViewSalaryDataSharedGridViewModel? SharedGrid { get; set; }
}

public sealed class ViewSalaryDataOptionViewModel
{
    public string Value { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class ViewSalaryDataEmployeeViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool Selected { get; set; }
}

public sealed class ViewSalaryDataSharedGridViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public IReadOnlyList<ViewSalaryDataSharedGridRowViewModel> Rows { get; set; } = [];
}

public sealed class ViewSalaryDataSharedGridRowViewModel
{
    public string ShortName { get; set; } = string.Empty;

    public decimal Actual { get; set; }

    public decimal Earned { get; set; }

    public decimal Lop { get; set; }

    public decimal Arrears { get; set; }

    public decimal Adjustments { get; set; }

    public decimal ArrAdj { get; set; }
}

public sealed class ViewSalaryDataViewerViewModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string Family { get; set; } = string.Empty;

    public string ComponentType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string TargetUrl { get; set; } = string.Empty;

    public bool UsesSharedHost { get; set; }
}
