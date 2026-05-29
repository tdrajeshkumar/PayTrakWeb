namespace PayTrakWeb.Business.RevokeProcess.Models;

public sealed class RevokeProcessExecutionResult
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime RevokedOn { get; set; }

    public string RevokedBy { get; set; } = string.Empty;

    public RevokeProcessValidationResult Validation { get; set; } = new();
}
