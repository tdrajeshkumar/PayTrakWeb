namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class CopyComponentWorkspaceDto
{
    public IReadOnlyList<CopyComponentPayGroupDto> PayGroups { get; set; } = [];

    public IReadOnlyList<CopyComponentItemDto> SourceComponents { get; set; } = [];

    public IReadOnlyList<int> SelectedComponentIds { get; set; } = [];

    public IReadOnlyList<CopyComponentItemDto> TargetOnlyComponents { get; set; } = [];
}

public sealed class CopyComponentPayGroupDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;
}

public sealed class CopyComponentItemDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;
}
