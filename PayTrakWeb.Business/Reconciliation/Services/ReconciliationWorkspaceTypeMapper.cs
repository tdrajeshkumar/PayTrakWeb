using PayTrakWeb.Business.Reconciliation.Models;

namespace PayTrakWeb.Business.Reconciliation.Services;

public static class ReconciliationWorkspaceTypeMapper
{
    public static ReconciliationWorkspaceType FromRouteKey(string? routeKey)
    {
        return (routeKey ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "gross-variance" or "gross" => ReconciliationWorkspaceType.GrossVariance,
            "component-variance" or "component" => ReconciliationWorkspaceType.ComponentVariance,
            "tax-variance" or "tax" => ReconciliationWorkspaceType.TaxVariance,
            _ => throw new ArgumentException("Unknown reconciliation workspace.")
        };
    }

    public static string ToRouteKey(ReconciliationWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            ReconciliationWorkspaceType.GrossVariance => "gross-variance",
            ReconciliationWorkspaceType.ComponentVariance => "component-variance",
            ReconciliationWorkspaceType.TaxVariance => "tax-variance",
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unsupported reconciliation workspace.")
        };
    }

    public static string ToTitle(ReconciliationWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            ReconciliationWorkspaceType.GrossVariance => "Gross Variance Reconciliation",
            ReconciliationWorkspaceType.ComponentVariance => "Component Variance Reconciliation",
            ReconciliationWorkspaceType.TaxVariance => "Tax Variance Reconciliation",
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unsupported reconciliation workspace.")
        };
    }
}
