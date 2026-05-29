namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class PaySheetHeaderSettingWorkspaceDto
{
    public IReadOnlyList<PaySheetHeaderPayGroupDto> PayGroups { get; set; } = [];

    public IReadOnlyList<PaySheetHeaderColumnDto> AvailableColumns { get; set; } = [];

    public IReadOnlyList<PaySheetHeaderSelectionDto> SelectedColumns { get; set; } = [];
}

public sealed class PaySheetHeaderPayGroupDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;
}

public sealed class PaySheetHeaderColumnDto
{
    public string ActualColumn { get; set; } = string.Empty;

    public string DisplayColumn { get; set; } = string.Empty;
}

public sealed class PaySheetHeaderSelectionDto
{
    public string ActualColumn { get; set; } = string.Empty;

    public string DisplayColumn { get; set; } = string.Empty;

    public int SequenceNo { get; set; }

    public bool IsRequired { get; set; }
}
