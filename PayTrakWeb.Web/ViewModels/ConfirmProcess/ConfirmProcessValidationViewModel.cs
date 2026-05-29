namespace PayTrakWeb.Web.ViewModels.ConfirmProcess;

public sealed class ConfirmProcessValidationViewModel
{
    public bool CanConfirm { get; set; }

    public IReadOnlyList<string> BlockingIssues { get; set; } = [];

    public IReadOnlyList<string> Warnings { get; set; } = [];

    public ConfirmReadinessSummaryViewModel Summary { get; set; } = new();
}
