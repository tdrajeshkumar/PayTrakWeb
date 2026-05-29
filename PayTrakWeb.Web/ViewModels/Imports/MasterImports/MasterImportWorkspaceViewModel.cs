namespace PayTrakWeb.Web.ViewModels.Imports.MasterImports;

public sealed class MasterImportWorkspaceViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public List<MasterImportOptionViewModel> Masters { get; set; } = [];
}
