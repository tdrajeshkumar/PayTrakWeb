using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Services;

public sealed class HybridTransactionImportHost : IHybridTransactionImportHost
{
    private readonly IHybridImportWorkspaceContextProvider _workspaceContextProvider;
    private readonly IHybridImportComponentMetadataResolver _componentMetadataResolver;
    private readonly IHybridImportDynamicSchemaBuilder _schemaBuilder;
    private readonly IHybridImportValidationContextResolver _validationContextResolver;

    public HybridTransactionImportHost(
        IHybridImportWorkspaceContextProvider workspaceContextProvider,
        IHybridImportComponentMetadataResolver componentMetadataResolver,
        IHybridImportDynamicSchemaBuilder schemaBuilder,
        IHybridImportValidationContextResolver validationContextResolver)
    {
        _workspaceContextProvider = workspaceContextProvider;
        _componentMetadataResolver = componentMetadataResolver;
        _schemaBuilder = schemaBuilder;
        _validationContextResolver = validationContextResolver;
    }

    public async Task<HybridTransactionImportHostContext> LoadAsync(
        HybridImportContextRequest request,
        CancellationToken cancellationToken = default)
    {
        var workspace = await _workspaceContextProvider.GetAsync(request, cancellationToken).ConfigureAwait(false);
        var components = await _componentMetadataResolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        var schema = await _schemaBuilder.BuildAsync(request, workspace, components, cancellationToken).ConfigureAwait(false);
        var validation = await _validationContextResolver.ResolveAsync(request, components, cancellationToken).ConfigureAwait(false);

        return new HybridTransactionImportHostContext
        {
            Workspace = workspace,
            Components = components,
            Schema = schema,
            Validation = validation
        };
    }
}
