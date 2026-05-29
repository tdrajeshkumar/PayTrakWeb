using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Models;

public class ImportDefinition
{
    public string ImportType { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string DumpTableName { get; set; } = string.Empty;

    public string JsonSchemaName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public bool SupportsRevisionMode { get; set; }

    public bool SupportsEditMode { get; set; }

    public bool RequiresDuplicateValidation { get; set; }

    public bool RequiresMasterValidation { get; set; }

    public string CommitStrategyName { get; set; } = string.Empty;

    public string? SchemaBuilder { get; set; }

    public WorkflowFamily WorkflowFamily { get; set; }

    public WorkspaceHostType WorkspaceHostType { get; set; }

    public List<string> RequiredHeaders { get; set; } = [];

    public bool AllowUnexpectedHeaders { get; set; }

    public int MinimumColumnCount { get; set; }
}
