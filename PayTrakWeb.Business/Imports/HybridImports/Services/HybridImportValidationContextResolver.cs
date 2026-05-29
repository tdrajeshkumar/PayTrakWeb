using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Abstractions;
using PayTrakWeb.Business.Imports.HybridImports.Models;

namespace PayTrakWeb.Business.Imports.HybridImports.Services;

public sealed class HybridImportValidationContextResolver : IHybridImportValidationContextResolver
{
    private readonly IFixedSalaryImportMetadataService _fixedSalaryMetadataService;
    private readonly ITransactionEmployeeService _transactionEmployeeService;

    public HybridImportValidationContextResolver(
        IFixedSalaryImportMetadataService fixedSalaryMetadataService,
        ITransactionEmployeeService transactionEmployeeService)
    {
        _fixedSalaryMetadataService = fixedSalaryMetadataService;
        _transactionEmployeeService = transactionEmployeeService;
    }

    public async Task<HybridImportValidationContext> ResolveAsync(
        HybridImportContextRequest request,
        IReadOnlyList<HybridImportComponentDescriptor> components,
        CancellationToken cancellationToken = default)
    {
        IReadOnlySet<string> employeeCodes;
        if (string.Equals(request.ImportType, ImportTypes.FixedSalary, StringComparison.OrdinalIgnoreCase))
        {
            employeeCodes = await _fixedSalaryMetadataService.GetEmployeeCodesAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var moduleType = HybridImportWorkspaceContextProvider.ResolveTransactionModuleType(request.ImportType);
            var employees = await _transactionEmployeeService.GetEmployeesAsync(
                moduleType ?? TransactionModuleType.VariableEarning,
                new TransactionFilterDto
                {
                    PayGroupId = request.PayGroupId,
                    WageFrom = request.WageDateFrom,
                    WageTo = request.WageDateTo
                },
                cancellationToken).ConfigureAwait(false);
            employeeCodes = employees.Select(item => item.EmployeeCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        return new HybridImportValidationContext
        {
            EmployeeCodes = employeeCodes,
            EmployeeCount = employeeCodes.Count,
            ComponentCount = components.Count,
            Components = components.ToDictionary(component => component.ComponentCode, StringComparer.OrdinalIgnoreCase)
        };
    }
}
