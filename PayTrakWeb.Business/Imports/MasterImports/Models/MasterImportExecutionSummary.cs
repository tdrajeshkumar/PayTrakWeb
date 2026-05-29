namespace PayTrakWeb.Business.Imports.MasterImports.Models;

public sealed class MasterImportExecutionSummary
{
    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int ErrorRows { get; set; }

    public int SkippedRows { get; set; }

    public int InsertedRows { get; set; }

    public DateTime StartedAtUtc { get; set; }

    public DateTime? EndedAtUtc { get; set; }

    public TimeSpan Duration => (EndedAtUtc ?? DateTime.UtcNow) - StartedAtUtc;
}
