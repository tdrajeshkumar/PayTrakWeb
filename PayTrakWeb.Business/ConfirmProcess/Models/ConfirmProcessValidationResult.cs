namespace PayTrakWeb.Business.ConfirmProcess.Models;

public sealed class ConfirmProcessValidationResult
{
    public bool CanConfirm { get; set; }

    public IReadOnlyList<string> BlockingIssues { get; set; } = [];

    public IReadOnlyList<string> Warnings { get; set; } = [];

    public ConfirmReadinessSummary Summary { get; set; } = new();
}
