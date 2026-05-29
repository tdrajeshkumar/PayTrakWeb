namespace PayTrakWeb.Business.Imports.MasterImports.Models;

public sealed class MasterImportContextDefinition
{
    public string MasterName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string TargetTableName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;

    public string SchemaDefinition { get; set; } = "MasterImport.json";
}
