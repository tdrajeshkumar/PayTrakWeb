namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridTransactionImportHostContext
{
    public HybridImportWorkspaceContext Workspace { get; set; } = new();

    public IReadOnlyList<HybridImportComponentDescriptor> Components { get; set; } = [];

    public HybridImportSchemaDefinition Schema { get; set; } = new();

    public HybridImportValidationContext Validation { get; set; } = new();
}
