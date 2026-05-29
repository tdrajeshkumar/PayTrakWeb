using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.ViewModels.Utilities;

public sealed class CopyComponentWorkspaceViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "Copy Component";

    public int SourcePayGroupId { get; set; }

    public int TargetPayGroupId { get; set; }

    public IReadOnlyList<SelectListItem> PayGroups { get; set; } = [];

    public IReadOnlyList<CopyComponentListItemViewModel> SourceComponents { get; set; } = [];

    public IReadOnlyList<int> SelectedComponentIds { get; set; } = [];

    public IReadOnlyList<CopyComponentListItemViewModel> TargetOnlyComponents { get; set; } = [];

    public string? StatusMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public bool CanEdit => SourcePayGroupId > 0 && TargetPayGroupId > 0 && SourcePayGroupId != TargetPayGroupId;
}

public sealed class CopyComponentListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;

    public string DisplayText => string.IsNullOrWhiteSpace(ShortName) ? Name : $"{ShortName} - {Name}";
}
