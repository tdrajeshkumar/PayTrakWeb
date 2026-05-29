namespace PayTrakWeb.Web.ViewModels.Imports.MasterImports;

public sealed class MasterImportActivityLogViewModel
{
    public DateTime ActionOn { get; set; }

    public string ActionName { get; set; } = string.Empty;

    public string Details { get; set; } = string.Empty;
}
