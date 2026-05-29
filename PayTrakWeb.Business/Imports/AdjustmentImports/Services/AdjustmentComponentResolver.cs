using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentComponentResolver : IAdjustmentComponentResolver
{
    private readonly IAdjustmentComponentMetadataProvider _metadataProvider;

    public AdjustmentComponentResolver(IAdjustmentComponentMetadataProvider metadataProvider)
    {
        _metadataProvider = metadataProvider;
    }

    public async Task<AdjustmentComponentResolutionResult> ResolveAsync(
        AdjustmentImportContext context,
        string componentCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(componentCode))
        {
            return new AdjustmentComponentResolutionResult
            {
                FailureReason = "Component code is required."
            };
        }

        var components = await _metadataProvider.GetComponentsAsync(context, cancellationToken).ConfigureAwait(false);
        var component = components.FirstOrDefault(item =>
            string.Equals(item.ComponentCode, componentCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (component is null)
        {
            return new AdjustmentComponentResolutionResult
            {
                IsResolved = false,
                IsEligible = false,
                FailureReason = $"Component '{componentCode}' is not mapped for the selected pay group and adjustment type."
            };
        }

        return new AdjustmentComponentResolutionResult
        {
            IsResolved = true,
            IsEligible = true,
            Component = component
        };
    }
}
