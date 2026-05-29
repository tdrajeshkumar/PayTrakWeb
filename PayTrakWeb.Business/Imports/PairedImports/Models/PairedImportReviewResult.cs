using PayTrakWeb.Business.Imports.PairedImports.Dtos;

namespace PayTrakWeb.Business.Imports.PairedImports.Models;

public sealed class PairedImportReviewResult
{
    public required Imports.Models.ImportSession Session { get; init; }

    public List<PairedImportReviewRowDto> Rows { get; init; } = [];
}
