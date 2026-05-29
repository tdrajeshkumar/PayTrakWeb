namespace PayTrakWeb.Data.Models.Imports;

public sealed class FixedSalaryImportComponentRecord
{
    public string ComponentCode { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
}
