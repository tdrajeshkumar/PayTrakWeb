namespace PayTrakWeb.Web.ViewModels.RevokeProcess;

public sealed class RevokeProcessValidationViewModel
{
    public bool CanRevoke { get; set; }

    public IReadOnlyList<string> BlockingIssues { get; set; } = [];

    public IReadOnlyList<string> Warnings { get; set; } = [];

    public RevokeReadinessSummaryViewModel Summary { get; set; } = new();
}
