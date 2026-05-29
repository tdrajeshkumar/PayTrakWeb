namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollProcessTargetRequest
{
    public int PayGroupId { get; set; }
    public string PayGroupName { get; set; } = string.Empty;
}
