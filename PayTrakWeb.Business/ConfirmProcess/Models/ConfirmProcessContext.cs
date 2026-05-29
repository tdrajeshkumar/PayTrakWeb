namespace PayTrakWeb.Business.ConfirmProcess.Models;

public sealed class ConfirmProcessContext
{
    public int CompanyId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string UserName { get; set; } = string.Empty;
}
