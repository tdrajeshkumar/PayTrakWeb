namespace PayTrakWeb.Business.Imports.Models;

public sealed class FixedSalaryImportComponent
{
    public string ComponentCode { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
}
