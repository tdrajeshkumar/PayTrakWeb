namespace PayTrakWeb.Business.Reconciliation.Models;

public sealed class ReconciliationWorkspaceCapabilities
{
    public ReconciliationWorkspaceType WorkspaceType { get; init; }

    public bool SupportsEmployeeFilter { get; init; } = true;

    public bool SupportsComponentFilter { get; init; } = true;

    public bool SupportsVarianceThreshold { get; init; } = true;

    public bool SupportsChangedOnlyFilter { get; init; } = true;

    public bool DefaultsToChangedOnly { get; init; }

    public bool SupportsDrillDown { get; init; } = true;

    public bool SupportsExport { get; init; }

    public bool SupportsAdjustmentImpact { get; init; } = true;

    public bool SupportsTaxReview { get; init; }

    public IReadOnlyList<string> ComponentScopes { get; init; } = [];
}
