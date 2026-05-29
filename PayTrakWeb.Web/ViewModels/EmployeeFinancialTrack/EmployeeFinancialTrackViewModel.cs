namespace PayTrakWeb.Web.ViewModels.EmployeeFinancialTrack;

public sealed class EmployeeFinancialTrackViewModel
{
    public string Title { get; set; } = "Employee Financial Track";

    public string Section { get; set; } = "Operations";

    public IReadOnlyList<EmployeeFinancialTrackCardViewModel> Cards { get; set; } = [];
}

public sealed class EmployeeFinancialTrackCardViewModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public string CurrentState { get; set; } = string.Empty;

    public string ImportState { get; set; } = string.Empty;

    public string LifecycleState { get; set; } = string.Empty;

    public string PrimaryActionLabel { get; set; } = string.Empty;

    public string? PrimaryActionUrl { get; set; }

    public IReadOnlyList<EmployeeFinancialTrackActionLinkViewModel> RelatedLinks { get; set; } = [];
}

public sealed class EmployeeFinancialTrackActionLinkViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}
