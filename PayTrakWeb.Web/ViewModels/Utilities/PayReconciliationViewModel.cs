using PayTrakWeb.Web.ViewModels.Reconciliation;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class PayReconciliationViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "Pay Reconciliation";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string ActiveState { get; set; } = "Active";

    public string PayGroupDescription { get; set; } = string.Empty;

    public string WageDateFrom { get; set; } = string.Empty;

    public string WageDateTo { get; set; } = string.Empty;

    public string SelectedReportType { get; set; } = string.Empty;

    public string ExcelPath { get; set; } = string.Empty;

    public string ExportFileToken { get; set; } = string.Empty;

    public int PageNumber { get; set; } = 1;

    public int TotalRows { get; set; }

    public int TotalPages { get; set; }

    public bool ShowResults { get; set; }

    public bool CanOpenExport => !string.IsNullOrWhiteSpace(ExportFileToken);

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<PayReconciliationReportTypeOptionViewModel> ReportTypes { get; set; } = [];

    public IReadOnlyList<ReconciliationVarianceRowViewModel> Rows { get; set; } = [];
}

public sealed class PayReconciliationReportTypeOptionViewModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}
