using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.HybridImports.Services;

public sealed class HybridImportWorkspaceContextProvider : IHybridImportWorkspaceContextProvider
{
    private readonly IImportDefinitionRegistry _definitionRegistry;
    private readonly ITransactionModuleResolver _moduleResolver;
    private readonly IOperationalContextService _operationalContextService;

    public HybridImportWorkspaceContextProvider(
        IImportDefinitionRegistry definitionRegistry,
        ITransactionModuleResolver moduleResolver,
        IOperationalContextService operationalContextService)
    {
        _definitionRegistry = definitionRegistry;
        _moduleResolver = moduleResolver;
        _operationalContextService = operationalContextService;
    }

    public async Task<HybridImportWorkspaceContext> GetAsync(
        HybridImportContextRequest request,
        CancellationToken cancellationToken = default)
    {
        var definition = _definitionRegistry.Get(request.ImportType);
        if (definition.WorkspaceHostType != WorkspaceHostType.HybridOperationalWorkspace)
        {
            throw new AppException($"Workflow '{request.ImportType}' is not a hybrid operational import.");
        }

        var moduleType = ResolveTransactionModuleType(request.ImportType);
        var moduleConfig = moduleType.HasValue ? _moduleResolver.Resolve(moduleType.Value) : null;
        var sourceShape = IsWideByEmployee(request.ImportType)
            ? HybridImportSourceShape.WideByEmployee
            : HybridImportSourceShape.LongForm;
        var changeMode = ResolveChangeMode(definition, request.ChangeMode);
        var operational = await _operationalContextService.ResolveAsync(new OperationalContextRequest
        {
            WorkspaceName = definition.ImportType,
            PayGroupId = request.PayGroupId,
            WageDateFrom = request.WageDateFrom,
            WageDateTo = request.WageDateTo,
            ExecutionMode = OperationalExecutionMode.Generate
        }, cancellationToken).ConfigureAwait(false);

        return new HybridImportWorkspaceContext
        {
            ImportType = definition.ImportType,
            DisplayName = definition.DisplayName,
            WorkflowFamily = definition.WorkflowFamily,
            WorkspaceHostType = definition.WorkspaceHostType,
            ChangeMode = changeMode,
            ExecutionMode = operational.Context.ExecutionMode,
            ExecutionKey = operational.Definition.ExecutionKey,
            SessionScope = operational.Definition.SessionScope,
            SchemaBuilder = definition.SchemaBuilder ?? string.Empty,
            SourceShape = sourceShape,
            SupportsRevisionMode = definition.SupportsRevisionMode,
            SupportsEditMode = definition.SupportsEditMode,
            SupportsDirectPersistence = moduleConfig?.SupportsDirectPersistence ?? false,
            SupportsStaging = moduleConfig?.SupportsStaging ?? true,
            PeriodManagedByPayGroup = moduleConfig?.PeriodManagedByPayGroup ?? true,
            ResolvedWageDateFrom = operational.Context.WagePeriod.FromDate,
            ResolvedWageDateTo = operational.Context.WagePeriod.ToDate,
            TransactionModuleType = moduleType,
            Title = moduleConfig?.Title ?? definition.DisplayName
        };
    }

    private static ChangeMode ResolveChangeMode(PayTrakWeb.Business.Imports.Models.ImportDefinition definition, ChangeMode requestedMode)
    {
        if (requestedMode != ChangeMode.Insert)
        {
            return requestedMode;
        }

        if (definition.SupportsEditMode)
        {
            return ChangeMode.Edit;
        }

        if (definition.SupportsRevisionMode)
        {
            return ChangeMode.Revision;
        }

        return ChangeMode.Insert;
    }

    internal static TransactionModuleType? ResolveTransactionModuleType(string importType)
    {
        if (string.Equals(importType, ImportTypes.VariableEarning, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.VariableEarning;
        }

        if (string.Equals(importType, ImportTypes.VariableDeduction, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.VariableDeduction;
        }

        if (string.Equals(importType, ImportTypes.VariableOthers, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.VariableOthers;
        }

        if (string.Equals(importType, ImportTypes.AdjustmentEarning, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.AdjustmentEarning;
        }

        if (string.Equals(importType, ImportTypes.AdjustmentDeduction, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.AdjustmentDeduction;
        }

        if (string.Equals(importType, ImportTypes.AdjustmentOthers, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.AdjustmentOthers;
        }

        if (string.Equals(importType, ImportTypes.SalaryAdjustment, StringComparison.OrdinalIgnoreCase))
        {
            return TransactionModuleType.AdjustmentEarning;
        }

        return null;
    }

    internal static bool IsWideByEmployee(string importType)
    {
        return string.Equals(importType, ImportTypes.FixedSalary, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ImportTypes.VariableEarning, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ImportTypes.VariableDeduction, StringComparison.OrdinalIgnoreCase)
               || string.Equals(importType, ImportTypes.VariableOthers, StringComparison.OrdinalIgnoreCase);
    }
}
