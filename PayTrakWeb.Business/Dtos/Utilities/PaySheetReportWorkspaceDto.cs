using PayTrakWeb.Business.Dtos.Common;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Dtos.Utilities;

public enum PaySheetReportAvailabilityStatus
{
    Supported = 0,
    Unsupported = 1,
    LegacyPlaceholder = 2
}

public enum PaySheetReportOutputKind
{
    ExcelWorkbook = 0,
    Csv = 1
}

public enum PaySheetReportStrategyKind
{
    GridSingleSheet = 0,
    ExportOnlyMultiSheet = 1,
    ExportOnlyCsv = 2,
    Unsupported = 3
}

public sealed class PaySheetReportDefinition
{
    public string Key { get; init; } = string.Empty;

    public string LegacyLabel { get; init; } = string.Empty;

    public string? StoredProcedure { get; init; }

    public bool SupportsPreview { get; init; }

    public bool SupportsExport { get; init; }

    public PaySheetReportOutputKind OutputKind { get; init; } = PaySheetReportOutputKind.ExcelWorkbook;

    public PaySheetReportStrategyKind StrategyKind { get; init; } = PaySheetReportStrategyKind.GridSingleSheet;

    public PaySheetReportAvailabilityStatus AvailabilityStatus { get; init; } = PaySheetReportAvailabilityStatus.Supported;

    public bool RequiresEmployeeScope { get; init; }

    public bool RequiresMonth { get; init; }

    public bool RequiresYear { get; init; }

    public bool RequiresPtLocation { get; init; }

    public string? DeclProof { get; init; }
}

public sealed class PaySheetExecutionContext
{
    public int PayGroupId { get; init; }

    public string PayGroupCode { get; init; } = string.Empty;

    public string PayGroupDescription { get; init; } = string.Empty;

    public int WageMonth { get; init; }

    public int WageYear { get; init; }

    public string MonthCode => new DateTime(2000, WageMonth, 1).ToString("MMM").ToUpperInvariant();

    public string ReportKey { get; init; } = string.Empty;

    public EmployeeScopeMode ScopeMode { get; init; } = EmployeeScopeMode.All;

    public IReadOnlyCollection<string> EmployeeCodes { get; init; } = [];

    public string? EmployeeCodesRaw { get; init; }

    public string? FilterKey { get; init; }

    public string? FilterValue { get; init; }

    public string? PtLocation { get; init; }

    public string UserId { get; init; } = "unknown";

    public string SessionId { get; init; } = string.Empty;
}

public sealed class PaySheetGridResult
{
    public IReadOnlyList<string> Columns { get; init; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; init; } = [];
}

public sealed class PaySheetGeneratedFile
{
    public string FileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public byte[] Content { get; init; } = [];
}

public sealed class PaySheetExecutionResult
{
    public PaySheetGridResult? Grid { get; init; }

    public PaySheetGeneratedFile? GeneratedFile { get; init; }

    public GeneratedArtifact? Artifact { get; init; }

    public string StatusMessage { get; init; } = string.Empty;
}

public sealed class PaySheetLocationOption
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}
