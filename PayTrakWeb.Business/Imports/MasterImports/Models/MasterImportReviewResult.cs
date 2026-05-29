using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.MasterImports.Models;

public sealed class MasterImportReviewResult
{
    public ImportSession Session { get; set; } = new();

    public MasterImportSessionContext Context { get; set; } = new();

    public MasterImportExecutionSummary Summary { get; set; } = new();

    public IReadOnlyList<MasterImportStageRow> Rows { get; set; } = [];

    public IReadOnlyList<ImportAuditEntry> ActivityLog { get; set; } = [];
}
