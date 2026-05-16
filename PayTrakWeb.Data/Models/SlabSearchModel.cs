namespace PayTrakWeb.Data.Models;

public sealed class SlabSearchModel
{
    public int Id { get; init; }
    public int PTLocationId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ShortName { get; init; } = string.Empty;
    public string SlabType { get; init; } = string.Empty;
    public string SlabTypeName { get; init; } = string.Empty;
    public string Month1 { get; init; } = string.Empty;
    public string Month2 { get; init; } = string.Empty;
    public string Purpose { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public int RangeCount { get; init; }
}
