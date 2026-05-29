namespace PayTrakWeb.Web.ViewModels.Setup;

public sealed class ImportWorkflowTargetOptionViewModel
{
    public string WorkflowName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;
}
