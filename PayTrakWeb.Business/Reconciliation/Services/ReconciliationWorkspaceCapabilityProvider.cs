using PayTrakWeb.Business.Reconciliation.Models;

namespace PayTrakWeb.Business.Reconciliation.Services;

public static class ReconciliationWorkspaceCapabilityProvider
{
    public static ReconciliationWorkspaceCapabilities GetCapabilities(ReconciliationWorkspaceType workspaceType)
    {
        return workspaceType switch
        {
            ReconciliationWorkspaceType.GrossVariance => new ReconciliationWorkspaceCapabilities
            {
                WorkspaceType = workspaceType,
                SupportsComponentFilter = true,
                ComponentScopes = ["Gross earnings", "Gross deductions", "Net pay"]
            },
            ReconciliationWorkspaceType.ComponentVariance => new ReconciliationWorkspaceCapabilities
            {
                WorkspaceType = workspaceType,
                SupportsComponentFilter = true,
                SupportsAdjustmentImpact = true,
                DefaultsToChangedOnly = true,
                ComponentScopes = ["Fixed components", "Formula components", "Variable components"]
            },
            ReconciliationWorkspaceType.TaxVariance => new ReconciliationWorkspaceCapabilities
            {
                WorkspaceType = workspaceType,
                SupportsComponentFilter = true,
                SupportsTaxReview = true,
                DefaultsToChangedOnly = true,
                ComponentScopes = ["Tax register components"]
            },
            _ => throw new ArgumentOutOfRangeException(nameof(workspaceType), workspaceType, "Unknown reconciliation workspace.")
        };
    }
}
