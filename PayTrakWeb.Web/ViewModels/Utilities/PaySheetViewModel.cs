using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Web.ViewModels.Common.EmployeeSearch;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class PaySheetViewModel
{
    public string Title { get; set; } = "Pay Sheet";

    public string Section { get; set; } = "Utilities";

    public int PayGroupId { get; set; }

    public string PayGroupDescription { get; set; } = string.Empty;

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string ReportKey { get; set; } = string.Empty;

    public string SelectionMode { get; set; } = "all";

    public string SelectedEmployeeCodesRaw { get; set; } = string.Empty;

    public string FilterKey { get; set; } = string.Empty;

    public string FilterValue { get; set; } = string.Empty;

    public string PtLocation { get; set; } = string.Empty;

    public string LastCommand { get; set; } = string.Empty;

    public string ExcelPath { get; set; } = string.Empty;

    public string ExportFileToken { get; set; } = string.Empty;

    public bool CanOpenExport => !string.IsNullOrWhiteSpace(ExportFileToken);

    public string StatusMessage { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public string WarningMessage { get; set; } = string.Empty;

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<PaySheetReportOptionViewModel> ReportTypes { get; set; } = [];

    public IReadOnlyList<PaySheetFilterOptionViewModel> FilterOptions { get; set; } = [];

    public IReadOnlyList<PaySheetFilterValueViewModel> FilterValues { get; set; } = [];

    public IReadOnlyList<PaySheetLocationOptionViewModel> PtLocations { get; set; } = [];

    public IReadOnlyList<PaySheetEmployeeViewModel> Employees { get; set; } = [];

    public PaySheetGridResultViewModel? GridResult { get; set; }

    public EmployeeSearchDrawerViewModel EmployeeDrawer { get; set; } = new();
}

public sealed class PaySheetReportOptionViewModel
{
    public string Key { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;

    public bool SupportsPreview { get; init; }

    public bool SupportsExport { get; init; }

    public bool RequiresPtLocation { get; init; }

    public PaySheetReportAvailabilityStatus AvailabilityStatus { get; init; }
}

public sealed class PaySheetFilterOptionViewModel
{
    public string Key { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}

public sealed class PaySheetFilterValueViewModel
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}

public sealed class PaySheetLocationOptionViewModel
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}

public sealed class PaySheetEmployeeViewModel
{
    public string EmployeeCode { get; init; } = string.Empty;

    public string EmployeeName { get; init; } = string.Empty;
}

public sealed class PaySheetGridResultViewModel
{
    public IReadOnlyList<string> Columns { get; init; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; init; } = [];
}
