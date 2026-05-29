using System.ComponentModel.DataAnnotations;

namespace PayTrakWeb.Web.ViewModels.Setup;

public sealed class MasterScreenMappingRowViewModel
{
    public Guid Id { get; set; }

    public string SheetName { get; set; } = string.Empty;

    [Required]
    public string WorkflowName { get; set; } = string.Empty;

    public string WorkflowDisplayName { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public string ValidationProfile { get; set; } = string.Empty;

    public string CommitStrategy { get; set; } = string.Empty;

    public string HeaderSummary { get; set; } = string.Empty;

    public string SavedSheetName { get; set; } = string.Empty;

    public string SchemaVersion { get; set; } = "Legacy workbook v1";

    public DateTime ModifiedOnUtc { get; set; }
}
