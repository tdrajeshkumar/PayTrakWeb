namespace PayTrakWeb.Business.ConfirmProcess.Models;

public sealed class ConfirmProcessExecutionResult
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime ConfirmedOn { get; set; }

    public string ConfirmedBy { get; set; } = string.Empty;

    public ConfirmProcessValidationResult Validation { get; set; } = new();
}
