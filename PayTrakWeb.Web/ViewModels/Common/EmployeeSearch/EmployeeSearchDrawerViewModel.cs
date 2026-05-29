namespace PayTrakWeb.Web.ViewModels.Common.EmployeeSearch;

public sealed class EmployeeSearchDrawerViewModel
{
    public string DrawerId { get; init; } = "employeeSearchDrawer";

    public string BackdropId { get; init; } = "employeeSearchDrawerBackdrop";

    public string Title { get; init; } = "Employee Selection";

    public string Subtitle { get; init; } = "Employees are loaded for the selected pay group.";

    public string ToggleButtonId { get; init; } = "btnToggleEmployeeDrawer";

    public string SearchInputId { get; init; } = "employeeSearchText";

    public string TableBodyId { get; init; } = "employeeSearchTableBody";

    public string LoadUrl { get; init; } = string.Empty;

    public string SelectionModeInputName { get; init; } = "selectionMode";

    public string SelectedCodesInputName { get; init; } = "selectedEmployeeCodes";

    public string FilterKeyInputName { get; init; } = "filterKey";

    public string FilterValueInputName { get; init; } = "filterValue";

    public string SelectionMode { get; init; } = "all";

    public string SelectedEmployeeCodesRaw { get; init; } = string.Empty;

    public string FilterKey { get; init; } = string.Empty;

    public string FilterValue { get; init; } = string.Empty;

    public bool SupportsFilterMode { get; init; }

    public bool SupportsIncludeTerminated { get; init; } = true;

    public string IncludeTerminatedInputName { get; init; } = "includeTerminatedEmployees";

    public string IncludeTerminatedLabel { get; init; } = "Include Terminated Employees";

    public bool IncludeTerminatedEmployees { get; init; }

    public bool CollapseFullSelectionToAllScope { get; init; }

    public bool SupportsPersistedSelection { get; init; }

    public string EmptyMessage { get; init; } = "Use Load Employees to load employees for the selected pay group.";

    public IReadOnlyList<EmployeeSearchDrawerOptionViewModel> FilterOptions { get; init; } = [];

    public IReadOnlyList<EmployeeSearchDrawerOptionViewModel> FilterValues { get; init; } = [];

    public IReadOnlyList<EmployeeSearchDrawerEmployeeViewModel> Employees { get; init; } = [];
}

public sealed class EmployeeSearchDrawerOptionViewModel
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}

public sealed class EmployeeSearchDrawerEmployeeViewModel
{
    public string EmployeeCode { get; init; } = string.Empty;

    public string EmployeeName { get; init; } = string.Empty;

    public bool IsSelected { get; init; }
}
