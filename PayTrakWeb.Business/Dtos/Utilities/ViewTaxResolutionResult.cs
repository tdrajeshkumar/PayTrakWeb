namespace PayTrakWeb.Business.Dtos.Utilities;

public enum ViewTaxResolutionStatus
{
    Success,
    FilterMode,
    ValidationError,
    ResolutionError
}

public enum ViewTaxResolutionMode
{
    Filter,
    Execute
}

public enum ViewTaxSurfaceKind
{
    Unknown,
    TaxDataSharedHost
}

public sealed class ViewTaxResolutionResult
{
    public ViewTaxResolutionStatus Status { get; init; } = ViewTaxResolutionStatus.ResolutionError;

    public ViewTaxResolutionMode Mode { get; init; } = ViewTaxResolutionMode.Filter;

    public ViewTaxSurfaceKind SurfaceKind { get; init; } = ViewTaxSurfaceKind.Unknown;

    public string? ModuleKey { get; init; }

    public string? SelectedEmployeeCode { get; init; }

    public int? FinancialYear { get; init; }

    public string? ValidationMessage { get; init; }

    public bool IsLegacyEquivalent { get; init; }
}
