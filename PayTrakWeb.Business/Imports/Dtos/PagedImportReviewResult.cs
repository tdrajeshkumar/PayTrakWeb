namespace PayTrakWeb.Business.Imports.Dtos;

public sealed class PagedImportReviewResult<T>
{
    public IReadOnlyList<T> Rows { get; set; } = [];

    public int TotalRows { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }
}
