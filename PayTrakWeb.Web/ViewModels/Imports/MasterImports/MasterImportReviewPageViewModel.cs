namespace PayTrakWeb.Web.ViewModels.Imports.MasterImports;

public sealed class MasterImportReviewPageViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public Guid SessionId { get; set; }

    public string MasterName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string SheetName { get; set; } = string.Empty;

    public string WorkflowName { get; set; } = string.Empty;

    public string TargetTableName { get; set; } = string.Empty;

    public MasterImportSessionViewModel Session { get; set; } = new();

    public MasterImportSummaryViewModel Summary { get; set; } = new();

    public List<MasterImportReviewRowViewModel> ErrorRows { get; set; } = [];

    public List<MasterImportActivityLogViewModel> ActivityLog { get; set; } = [];
}
