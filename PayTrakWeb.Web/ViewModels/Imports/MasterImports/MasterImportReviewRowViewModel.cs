namespace PayTrakWeb.Web.ViewModels.Imports.MasterImports;

public sealed class MasterImportReviewRowViewModel
{
    public int RowNumber { get; set; }

    public string ShortName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsValid { get; set; }

    public bool IsCommitted { get; set; }

    public string ValidationSummary { get; set; } = string.Empty;
}
