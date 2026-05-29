namespace PayTrakWeb.Business.Dtos.Utilities;

public enum ViewSalaryResolutionStatus
{
    Success,
    FilterMode,
    ValidationError,
    ResolutionError
}

public enum ViewSalaryResolutionMode
{
    Filter,
    Execute
}

public enum ViewSalarySurfaceKind
{
    Unknown,
    FixedSalaryDetail,
    VariableTransactionWorkspace,
    FormulaSharedHost
}

public sealed class ViewSalaryResolutionResult
{
    public ViewSalaryResolutionStatus Status { get; init; } = ViewSalaryResolutionStatus.ResolutionError;

    public ViewSalaryResolutionMode Mode { get; init; } = ViewSalaryResolutionMode.Filter;

    public ViewSalarySurfaceKind SurfaceKind { get; init; } = ViewSalarySurfaceKind.Unknown;

    public int? CalculationTypeId { get; init; }

    public int? ComponentTypeId { get; init; }

    public string? ModuleKey { get; init; }

    public string? ValidationMessage { get; init; }

    public bool IsLegacyEquivalent { get; init; }
}
