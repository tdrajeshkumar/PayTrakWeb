namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class ViewSalaryResolutionRequest
{
    public int ComponentTypeId { get; init; }

    public int CalculationTypeId { get; init; }

    public int PayGroupId { get; init; }

    public DateTime WagePeriodFrom { get; init; }

    public DateTime WagePeriodTo { get; init; }
}
