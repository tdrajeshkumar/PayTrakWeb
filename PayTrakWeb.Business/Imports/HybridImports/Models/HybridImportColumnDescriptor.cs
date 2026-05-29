namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridImportColumnDescriptor
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public string? ComponentCode { get; set; }

    public bool IsRequired { get; set; }

    public bool IsReviewOnly { get; set; }

    public bool IsDynamicComponent { get; set; }

    public bool AllowNegative { get; set; }

    public int DecimalPrecision { get; set; } = 2;
}
