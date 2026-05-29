namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridImportComponentDescriptor
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool AllowNegative { get; set; }

    public int DecimalPrecision { get; set; } = 2;
}
