namespace PayTrakWeb.Data.Models.Utilities;

public sealed class PaySheetReportTableRecord
{
    public string Name { get; init; } = string.Empty;

    public IReadOnlyList<string> Columns { get; init; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; init; } = [];
}

public sealed class PaySheetReportDataRecord
{
    public IReadOnlyList<PaySheetReportTableRecord> Tables { get; init; } = [];
}

public sealed class PaySheetLocationRecord
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}
