using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports;
using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Imports.HybridImports.Services;

public sealed class HybridImportComponentMetadataResolver : IHybridImportComponentMetadataResolver
{
    private readonly IFixedSalaryImportMetadataService _fixedSalaryMetadataService;
    private readonly IAdjustmentComponentMetadataProvider _adjustmentMetadataProvider;
    private readonly ITransactionComponentRepository _transactionComponentRepository;

    public HybridImportComponentMetadataResolver(
        IFixedSalaryImportMetadataService fixedSalaryMetadataService,
        IAdjustmentComponentMetadataProvider adjustmentMetadataProvider,
        ITransactionComponentRepository transactionComponentRepository)
    {
        _fixedSalaryMetadataService = fixedSalaryMetadataService;
        _adjustmentMetadataProvider = adjustmentMetadataProvider;
        _transactionComponentRepository = transactionComponentRepository;
    }

    public async Task<IReadOnlyList<HybridImportComponentDescriptor>> ResolveAsync(
        HybridImportContextRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ImportType, ImportTypes.FixedSalary, StringComparison.OrdinalIgnoreCase))
        {
            var components = await _fixedSalaryMetadataService.GetImportableComponentsAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
            return components.Select(component => new HybridImportComponentDescriptor
            {
                ColumnKey = component.ComponentCode,
                HeaderText = component.HeaderText,
                ComponentCode = component.ComponentCode,
                ComponentName = component.HeaderText,
                DisplayOrder = component.DisplayOrder,
                AllowNegative = false,
                DecimalPrecision = 2
            }).ToList();
        }

        var moduleType = HybridImportWorkspaceContextProvider.ResolveTransactionModuleType(request.ImportType);
        if (moduleType.HasValue && IsVariableModule(moduleType.Value))
        {
            var records = await _transactionComponentRepository.GetComponentsAsync(
                request.PayGroupId,
                ResolveComponentTypeId(moduleType.Value),
                3,
                cancellationToken).ConfigureAwait(false);
            return records.Select(record => new HybridImportComponentDescriptor
            {
                ColumnKey = record.ColumnKey,
                HeaderText = record.HeaderText,
                ComponentCode = record.ComponentCode,
                ComponentName = record.HeaderText,
                DisplayOrder = record.DisplayOrder,
                AllowNegative = false,
                DecimalPrecision = 2
            }).ToList();
        }

        if (moduleType.HasValue)
        {
            var adjustmentComponents = await _adjustmentMetadataProvider.GetComponentsAsync(
                new AdjustmentImportContext
                {
                    PayGroupId = request.PayGroupId,
                    WageMonth = request.WageDateFrom?.Month ?? 1,
                    WageYear = request.WageDateFrom?.Year ?? DateTime.UtcNow.Year,
                    ImportType = AdjustmentImportTypeMapper.FromImportType(request.ImportType)
                },
                cancellationToken).ConfigureAwait(false);

            return adjustmentComponents.Select(component => new HybridImportComponentDescriptor
            {
                ColumnKey = component.ComponentCode,
                HeaderText = component.ComponentCode,
                ComponentCode = component.ComponentCode,
                ComponentName = component.ComponentName,
                DisplayOrder = component.DisplayOrder,
                AllowNegative = component.AllowNegative,
                DecimalPrecision = component.DecimalPrecision
            }).ToList();
        }

        throw new AppException($"Workflow '{request.ImportType}' is not supported by the hybrid component resolver.");
    }

    private static bool IsVariableModule(TransactionModuleType moduleType)
    {
        return moduleType is TransactionModuleType.VariableEarning
            or TransactionModuleType.VariableDeduction
            or TransactionModuleType.VariableOthers;
    }

    private static int ResolveComponentTypeId(TransactionModuleType moduleType)
    {
        return moduleType switch
        {
            TransactionModuleType.VariableEarning => 2,
            TransactionModuleType.VariableDeduction => 1,
            TransactionModuleType.VariableOthers => 3,
            _ => throw new AppException($"Module '{moduleType}' does not map to a variable salary component type.")
        };
    }
}
