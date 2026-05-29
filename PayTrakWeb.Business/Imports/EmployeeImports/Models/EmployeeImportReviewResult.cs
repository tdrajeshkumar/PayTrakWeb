using PayTrakWeb.Business.Imports.EmployeeImports.Dtos;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Models;

public sealed class EmployeeImportReviewResult
{
    public required Imports.Models.ImportSession Session { get; init; }

    public List<EmployeeImportReviewRowDto> Rows { get; init; } = [];
}
