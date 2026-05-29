namespace PayTrakWeb.Data.Models.Utilities;

public sealed class PaySheetHeaderColumnRecord
{
    public int Id { get; set; }

    public string ActualColumn { get; set; } = string.Empty;

    public string DisplayColumn { get; set; } = string.Empty;
}

public sealed class PaySheetHeaderSettingRecord
{
    public int PayGroupId { get; set; }

    public string ColumnName { get; set; } = string.Empty;

    public string DisplayColumn { get; set; } = string.Empty;

    public int SequenceNo { get; set; }

    public bool IsRequired { get; set; }
}
