using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Dtos;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;

public sealed class LeaveReimbursementImportReviewResult
{
    public ImportSession Session { get; set; } = new();

    public IReadOnlyList<LeaveReimbursementImportReviewRowDto> Rows { get; set; } = [];
}
