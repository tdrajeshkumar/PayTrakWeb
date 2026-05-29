using Microsoft.AspNetCore.Http;

namespace PayTrakWeb.Web.ViewModels.Setup;

public sealed class MasterScreenMappingViewModel
{
    public string Title { get; set; } = "Import Authority Registry";

    public string Section { get; set; } = "Setup";

    public IFormFile? WorkbookFile { get; set; }

    public string WorkbookPath { get; set; } = string.Empty;

    public WorkbookMetadataViewModel? Workbook { get; set; }

    public List<ImportWorkflowTargetOptionViewModel> AvailableTargets { get; set; } = [];

    public List<string> WorkbookSheetNames { get; set; } = [];

    public List<MasterScreenMappingRowViewModel> Rows { get; set; } = [];

    public List<MasterScreenMappingRowViewModel> SavedMappings { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }
}
