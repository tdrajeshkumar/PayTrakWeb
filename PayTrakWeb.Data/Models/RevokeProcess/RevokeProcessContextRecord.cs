namespace PayTrakWeb.Data.Models.RevokeProcess;

public sealed class RevokeProcessContextRecord
{
    public int CompanyId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string RevokeReason { get; set; } = string.Empty;
}
