namespace PayTrakWeb.Data.Models.Imports;

public sealed class MasterImportSessionContextRecord
{
    public Guid SessionId { get; set; }

    public string MasterName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string SheetName { get; set; } = string.Empty;

    public string TargetTableName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;

    public string SchemaDefinition { get; set; } = string.Empty;

    public string UploadedBy { get; set; } = string.Empty;

    public DateTime CreatedOnUtc { get; set; }
}
