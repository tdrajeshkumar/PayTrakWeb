namespace PayTrakWeb.Data.Models.Adjustments;

public sealed class PagedDataResult<T>
{
    public IReadOnlyList<T> Rows { get; set; } = [];

    public int TotalRows { get; set; }
}
