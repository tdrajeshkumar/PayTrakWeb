namespace PayTrakWeb.Business.Dtos;

public sealed class PayGroupSaveRequestDto
{
    public PayGroupDto Header { get; set; } = new();
    public IReadOnlyList<int> ComponentIds { get; set; } = [];
}
