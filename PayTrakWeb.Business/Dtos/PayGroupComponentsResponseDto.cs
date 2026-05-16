namespace PayTrakWeb.Business.Dtos;

public sealed class PayGroupComponentsResponseDto
{
    public IReadOnlyList<PayGroupComponentDto> AllComponents { get; set; } = [];
    public IReadOnlyList<int> SelectedIds { get; set; } = [];
}
