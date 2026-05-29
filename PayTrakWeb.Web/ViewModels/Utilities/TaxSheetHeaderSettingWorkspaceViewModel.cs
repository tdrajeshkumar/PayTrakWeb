namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class TaxSheetHeaderSettingWorkspaceViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "Tax Sheet Header Setting";

    public string WorkspaceVersion { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetHeaderSettingRowViewModel> Rows { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class TaxSheetHeaderSettingRowViewModel
{
    public string TaxColumnName { get; set; } = string.Empty;

    public string ComponentType { get; set; } = string.Empty;

    public decimal SequenceOrder { get; set; }

    public bool TaxSheet { get; set; }

    public bool OneTimeTax { get; set; }

    public bool Arrear { get; set; }

    public string ComponentTypeLabel => ComponentType == "P" ? "Payroll" : ComponentType == "T" ? "Tax" : ComponentType;

    public bool IsActive => TaxSheet || OneTimeTax || Arrear;
}
