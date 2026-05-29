using PayTrakWeb.Business.Imports.Dtos;

namespace PayTrakWeb.Web.ViewModels.Imports;

public sealed class ImportReviewViewModel
{
    public string Title { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;

    public required ImportSessionDto Session { get; set; }

    public List<ImportReviewRowDto> Rows { get; set; } = [];

    public int TotalStagedRows { get; set; }

    public int InvalidStageRows { get; set; }

    public int DuplicateStageRows { get; set; }

    public string CurrentFilter { get; set; } = "all";
}
