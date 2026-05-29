namespace PayTrakWeb.Business.RevokeProcess.Models;

public sealed class RevokeProcessContext
{
    public int CompanyId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string RevokeReason { get; set; } = string.Empty;
}
