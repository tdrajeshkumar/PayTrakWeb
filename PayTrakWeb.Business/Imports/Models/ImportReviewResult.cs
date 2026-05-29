using PayTrakWeb.Business.Imports.Dtos;

namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportReviewResult
{
    public required ImportSession Session { get; init; }

    public List<ImportReviewRowDto> Rows { get; init; } = [];
}
