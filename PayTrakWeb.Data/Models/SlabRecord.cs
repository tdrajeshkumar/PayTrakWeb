namespace PayTrakWeb.Data.Models;

public sealed class SlabRecord
{
    public int Id { get; init; }
    public string ShortName { get; init; } = string.Empty;
    public int SlabTypeId { get; init; }
    public string Gender { get; init; } = string.Empty;
    public IReadOnlyList<SlabRangeRecord> Ranges { get; init; } = [];
}
