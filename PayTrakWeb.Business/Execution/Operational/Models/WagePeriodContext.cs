namespace PayTrakWeb.Business.Execution.Operational.Models;

public sealed class WagePeriodContext
{
    public DateTime? FromDate { get; init; }

    public DateTime? ToDate { get; init; }

    public string? MonthCode { get; init; }

    public int? Year { get; init; }
}
