using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportExecutionResolver : IImportExecutionResolver
{
    private readonly IImportDefinitionRegistry _definitionRegistry;

    public ImportExecutionResolver(IImportDefinitionRegistry definitionRegistry)
    {
        _definitionRegistry = definitionRegistry;
    }

    public ImportExecutionDefinition Resolve(ImportExecutionContext context)
    {
        if (string.IsNullOrWhiteSpace(context.WorkflowName))
        {
            throw new AppException("Workflow name is required to resolve import execution.");
        }

        var definition = _definitionRegistry.Get(context.WorkflowName);
        var supportsChangeMode = context.ChangeMode switch
        {
            ChangeMode.Insert => true,
            ChangeMode.Edit => definition.SupportsEditMode,
            ChangeMode.Revision => definition.SupportsRevisionMode,
            _ => false
        };

        if (!supportsChangeMode)
        {
            throw new AppException($"Workflow '{definition.DisplayName}' does not support change mode '{context.ChangeMode}'.");
        }

        return new ImportExecutionDefinition
        {
            ExecutionKey = $"{definition.ImportType}:{context.ChangeMode}",
            SessionScope = SessionScope.User,
            WorkflowName = definition.ImportType,
            WorkflowFamily = context.WorkflowFamily ?? definition.WorkflowFamily,
            ChangeMode = context.ChangeMode,
            ValidationProfile = definition.ValidationProfile,
            CommitStrategy = definition.CommitStrategyName,
            SchemaBuilder = definition.SchemaBuilder,
            WorkspaceHostType = context.WorkspaceHostType ?? definition.WorkspaceHostType
        };
    }
}
