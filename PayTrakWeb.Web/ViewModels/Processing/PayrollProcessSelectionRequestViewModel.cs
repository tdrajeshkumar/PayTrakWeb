namespace PayTrakWeb.Web.ViewModels.Processing;

public sealed class PayrollProcessSelectionRequestViewModel
{
    public int PayGroupId { get; set; }
    public List<string> EmployeeCodes { get; set; } = [];
}
