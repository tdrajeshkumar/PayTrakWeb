namespace PayTrakWeb.Data.Models.Imports;

public sealed class MasterImportStageRecord
{
    public long StageId { get; set; }

    public Guid SessionId { get; set; }

    public string MasterName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string SheetName { get; set; } = string.Empty;

    public int RowNumber { get; set; }

    public string ShortName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsValid { get; set; }

    public string ValidationErrors { get; set; } = string.Empty;

    public bool IsCommitted { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime? CommittedOnUtc { get; set; }
}
