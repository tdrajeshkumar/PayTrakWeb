namespace PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;

public sealed class AdjustmentImportTemplateColumn
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public bool IsRequired { get; set; }

    public bool IsReviewOnly { get; set; }
}
