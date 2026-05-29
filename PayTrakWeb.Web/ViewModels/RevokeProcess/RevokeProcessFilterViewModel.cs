namespace PayTrakWeb.Web.ViewModels.RevokeProcess;

public sealed class RevokeProcessFilterViewModel
{
    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string RevokeReason { get; set; } = string.Empty;
}
