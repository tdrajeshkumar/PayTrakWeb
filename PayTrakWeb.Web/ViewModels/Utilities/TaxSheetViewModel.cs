using PayTrakWeb.Web.ViewModels.Transactions;
using PayTrakWeb.Web.ViewModels.Common.EmployeeSearch;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class TaxSheetViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "Tax Sheet";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string PayGroupDescription { get; set; } = string.Empty;

    public string WageDateFrom { get; set; } = string.Empty;

    public string WageDateTo { get; set; } = string.Empty;

    public bool ShowInactive { get; set; }

    public string SelectionMode { get; set; } = "all";

    public string SelectedEmployeeCodesRaw { get; set; } = string.Empty;

    public string FilterKey { get; set; } = string.Empty;

    public string FilterValue { get; set; } = string.Empty;

    public string CurrentEmployeeCode { get; set; } = string.Empty;

    public string ExcelPath { get; set; } = string.Empty;

    public string ExportFileToken { get; set; } = string.Empty;

    public string LastCommand { get; set; } = string.Empty;

    public int EmployeeSelectionTotalCount { get; set; }

    public int EmployeeSelectionSelectedCount { get; set; }

    public bool ContextLoaded { get; set; }

    public string? StatusMessage { get; set; }

    public string? WarningMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<TaxSheetFilterOptionViewModel> FilterOptions { get; set; } = [];

    public IReadOnlyList<TaxSheetFilterValueViewModel> FilterValues { get; set; } = [];

    public IReadOnlyList<TaxSheetEmployeeViewModel> Employees { get; set; } = [];

    public EmployeeSearchDrawerViewModel EmployeeDrawer { get; set; } = new();

    public TaxSheetRegisterViewModel? RegisterResult { get; set; }

    public TaxSheetPreviewViewModel? Preview { get; set; }

    public bool CanOpenExport => !string.IsNullOrWhiteSpace(ExportFileToken);
}

public sealed class TaxSheetFilterOptionViewModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class TaxSheetFilterValueViewModel
{
    public string Value { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class TaxSheetEmployeeViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public bool Selected { get; set; }
}

public sealed class TaxSheetRegisterViewModel
{
    public IReadOnlyList<string> Columns { get; set; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; set; } = [];
}

public sealed class TaxSheetPreviewViewModel
{
    public string PayGroupName { get; set; } = string.Empty;

    public string CurrentYearLabel { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string PanNumber { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public string DateOfJoining { get; set; } = string.Empty;

    public string DateOfLeaving { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetGrossSalaryRowViewModel> GrossSalaryRows { get; set; } = [];

    /// <summary>All non-computed sections (Tax Summary, HRA Exemptions, 80C, Other Deductions).</summary>
    public IReadOnlyList<TaxSheetSectionViewModel> Sections { get; set; } = [];

    /// <summary>The "Computed Values" section broken into four logical presentation groups.</summary>
    public IReadOnlyList<TaxSheetComputedGroupViewModel> ComputedGroups { get; set; } = [];
}

public sealed class TaxSheetGrossSalaryRowViewModel
{
    public string Description { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetMonthValueViewModel> MonthValues { get; set; } = [];

    public decimal? GrossSalary { get; set; }
}

public sealed class TaxSheetMonthValueViewModel
{
    public string Month { get; set; } = string.Empty;

    public decimal? Value { get; set; }
}

public sealed class TaxSheetSectionViewModel
{
    public string Title { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetFieldViewModel> Fields { get; set; } = [];
}

public sealed class TaxSheetFieldViewModel
{
    public string Label { get; set; } = string.Empty;

    public decimal? Amount { get; set; }

    public string TextValue { get; set; } = string.Empty;
}

// ?? Computed-values presentation grouping ????????????????????????????????????

public enum ComputedValueCategory
{
    /// <summary>
    /// Key was not found in <see cref="TaxComputedValueRules.CategoryByKey"/>.
    /// Logged as a warning at mapping time; rendered in a separate "Unclassified" panel
    /// so the value is never silently dropped.
    /// </summary>
    Unknown = 0,
    IncomeSummary = 1,
    TaxDeductions = 2,
    AnnualComputation = 3,
    MonthlyBreakdown = 4
}

public sealed class TaxSheetComputedGroupViewModel
{
    public ComputedValueCategory Category { get; init; }

    public string Title { get; init; } = string.Empty;

    /// <summary>Non-month key/value rows (IncomeSummary, TaxDeductions, AnnualComputation).</summary>
    public IReadOnlyList<TaxSheetFieldViewModel> Fields { get; init; } = [];

    /// <summary>Month-wise rows; populated only for MonthlyBreakdown.</summary>
    public IReadOnlyList<TaxSheetMonthlyTaxRowViewModel> MonthRows { get; init; } = [];

    public bool DefaultExpanded { get; init; }
}

public sealed class TaxSheetMonthlyTaxRowViewModel
{
    public string Month { get; init; } = string.Empty;

    public decimal? TaxAmount { get; init; }
}
