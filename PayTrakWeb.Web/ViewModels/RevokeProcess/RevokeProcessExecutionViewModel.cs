namespace PayTrakWeb.Web.ViewModels.RevokeProcess;

public sealed class RevokeProcessExecutionViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime RevokedOn { get; set; }

    public string RevokedBy { get; set; } = string.Empty;
}
