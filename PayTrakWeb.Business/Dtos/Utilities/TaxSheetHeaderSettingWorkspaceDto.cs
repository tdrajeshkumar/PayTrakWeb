namespace PayTrakWeb.Business.Dtos.Utilities;

public sealed class TaxSheetHeaderSettingWorkspaceDto
{
    public string WorkspaceVersion { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetHeaderSettingRowDto> Rows { get; set; } = [];
}

public sealed class TaxSheetHeaderSettingRowDto
{
    public string TaxColumnName { get; set; } = string.Empty;

    public string ComponentType { get; set; } = string.Empty;

    public decimal SequenceOrder { get; set; }

    public bool TaxSheet { get; set; }

    public bool OneTimeTax { get; set; }

    public bool Arrear { get; set; }
}
