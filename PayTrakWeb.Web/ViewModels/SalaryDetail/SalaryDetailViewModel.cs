using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Web.ViewModels.SalaryDetail;

public sealed class SalaryDetailViewModel
{
    public SalaryProcessingMode Mode { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public int InitialPayGroupId { get; set; }

    public string NavigationSection { get; set; } = string.Empty;
}
