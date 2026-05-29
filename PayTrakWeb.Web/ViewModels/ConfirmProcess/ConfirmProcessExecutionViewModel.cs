namespace PayTrakWeb.Web.ViewModels.ConfirmProcess;

public sealed class ConfirmProcessExecutionViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime ConfirmedOn { get; set; }

    public string ConfirmedBy { get; set; } = string.Empty;
}
