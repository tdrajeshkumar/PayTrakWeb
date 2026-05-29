namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public sealed class AdjustmentImportTemplateResult
{
    public IReadOnlyList<AdjustmentImportTemplateColumn> Columns { get; set; } = [];

    public IReadOnlyList<AdjustmentComponentMetadata> Components { get; set; } = [];
}
