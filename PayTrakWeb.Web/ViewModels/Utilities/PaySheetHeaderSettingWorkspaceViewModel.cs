using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class PaySheetHeaderSettingWorkspaceViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "Pay Sheet Header Setting";

    public int PayGroupId { get; set; }

    public IReadOnlyList<SelectListItem> PayGroups { get; set; } = [];

    public IReadOnlyList<PaySheetHeaderColumnViewModel> AvailableColumns { get; set; } = [];

    public IReadOnlyList<PaySheetHeaderSelectionViewModel> SelectedColumns { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public bool CanEdit => PayGroupId > 0;
}

public sealed class PaySheetHeaderColumnViewModel
{
    public string ActualColumn { get; set; } = string.Empty;

    public string DisplayColumn { get; set; } = string.Empty;

    public string DisplayText => string.IsNullOrWhiteSpace(DisplayColumn) ? ActualColumn : $"{DisplayColumn} ({ActualColumn})";
}

public sealed class PaySheetHeaderSelectionViewModel
{
    public string ActualColumn { get; set; } = string.Empty;

    public string DisplayColumn { get; set; } = string.Empty;

    public int SequenceNo { get; set; }

    public bool IsRequired { get; set; }

    public string DisplayText => string.IsNullOrWhiteSpace(DisplayColumn) ? ActualColumn : $"{DisplayColumn} ({ActualColumn})";
}
