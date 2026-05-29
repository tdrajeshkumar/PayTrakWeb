namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridImportSchemaDefinition
{
    public HybridImportSourceShape SourceShape { get; set; }

    public IReadOnlyList<HybridImportColumnDescriptor> Columns { get; set; } = [];

    public IReadOnlyList<string> AllowedHeaders { get; set; } = [];

    public IReadOnlyList<string> RequiredHeaders { get; set; } = [];
}
