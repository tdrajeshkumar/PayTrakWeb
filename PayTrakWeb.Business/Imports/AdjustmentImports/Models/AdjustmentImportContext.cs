namespace PayTrakWeb.Business.Imports.AdjustmentImports.Models;

public sealed class AdjustmentImportContext
{
    public Guid SessionId { get; set; }

    public int CompanyId { get; set; }

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public AdjustmentImportType ImportType { get; set; }

    public string UserName { get; set; } = string.Empty;
}
