namespace PayTrakWeb.Business.Dtos;

public sealed class SlabSaveRequestDto
{
    public int Id { get; init; }
    public string ShortName { get; init; } = string.Empty;
    public int SlabTypeId { get; init; }
    public string Gender { get; init; } = string.Empty;
    public IReadOnlyList<SlabRangeDto> Ranges { get; init; } = [];
}
