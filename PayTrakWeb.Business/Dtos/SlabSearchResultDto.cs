namespace PayTrakWeb.Business.Dtos;

public sealed class SlabSearchResultDto
{
    public int Id { get; init; }
    public string ShortName { get; init; } = string.Empty;
    public string SlabTypeName { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public int RangeCount { get; init; }
}
