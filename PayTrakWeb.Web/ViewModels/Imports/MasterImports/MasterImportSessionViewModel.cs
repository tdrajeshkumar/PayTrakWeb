using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Web.ViewModels.Imports.MasterImports;

public sealed class MasterImportSessionViewModel
{
    public Guid SessionId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public ImportWorkflowState WorkflowState { get; set; }

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public bool HasDuplicates { get; set; }
}
