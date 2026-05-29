namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class ViewTaxResolutionRequest
{
    public int PayGroupId { get; init; }

    public int WageMonth { get; init; }

    public int WageYear { get; init; }

    public string ActiveState { get; init; } = "Active";

    public string? SelectedEmployeeCode { get; init; }
}
