using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Web.ViewModels.Imports.AdjustmentImports;

public sealed class AdjustmentImportSessionViewModel
{
    public Guid SessionId { get; set; }

    public string ImportType { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public ImportWorkflowState WorkflowState { get; set; }

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public bool HasDuplicates { get; set; }

    public int? PayGroupId { get; set; }

    public DateTime? WageDateFrom { get; set; }

    public DateTime? WageDateTo { get; set; }
}
