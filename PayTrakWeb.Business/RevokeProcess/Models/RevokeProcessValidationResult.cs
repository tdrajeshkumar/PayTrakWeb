namespace PayTrakWeb.Business.RevokeProcess.Models;

public sealed class RevokeProcessValidationResult
{
    public bool CanRevoke { get; set; }

    public IReadOnlyList<string> BlockingIssues { get; set; } = [];

    public IReadOnlyList<string> Warnings { get; set; } = [];

    public RevokeReadinessSummary Summary { get; set; } = new();
}
