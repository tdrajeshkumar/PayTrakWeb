namespace PayTrakWeb.Business.Imports.MasterImports.Models;

public sealed class MasterImportStageRow
{
    public Guid SessionId { get; set; }

    public string MasterName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string SheetName { get; set; } = string.Empty;

    public int RowNumber { get; set; }

    public string ShortName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsValid { get; set; }

    public List<string> ValidationErrors { get; set; } = [];

    public bool IsCommitted { get; set; }
}
