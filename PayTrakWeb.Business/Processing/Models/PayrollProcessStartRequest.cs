namespace PayTrakWeb.Business.Processing.Models;

public sealed class PayrollProcessStartRequest
{
    public string UserName { get; set; } = string.Empty;
    public IReadOnlyList<PayrollProcessTargetRequest> Targets { get; set; } = [];
}
