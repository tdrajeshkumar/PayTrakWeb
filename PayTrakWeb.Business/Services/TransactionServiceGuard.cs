using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services;

internal static class TransactionServiceGuard
{
    public static TransactionModuleConfigurationDto ResolveModule(
        ITransactionModuleResolver resolver,
        TransactionModuleType moduleType)
    {
        return resolver.Resolve(moduleType);
    }

    public static void EnsurePayGroupSelected(int payGroupId)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Pay group is required.");
        }
    }

    public static void EnsureSupportsSaveSelection(TransactionModuleConfigurationDto configuration)
    {
        if (!configuration.SupportsSaveSelection)
        {
            throw new AppException("Save selection is not enabled for this transaction module.");
        }
    }

    public static void EnsureSupportsLoadSelection(TransactionModuleConfigurationDto configuration)
    {
        if (!configuration.SupportsLoadSelection)
        {
            throw new AppException("Load selection is not enabled for this transaction module.");
        }
    }

    public static void EnsureSupportsGridRetrieval(TransactionModuleConfigurationDto configuration)
    {
        if (!configuration.SupportsGridRetrieval)
        {
            throw new AppException("Grid retrieval is not enabled for this transaction module yet.");
        }
    }

    public static void EnsureSupportsGridSave(TransactionModuleConfigurationDto configuration)
    {
        if (!configuration.SupportsGridSave)
        {
            throw new AppException("Grid save is not enabled for this transaction module yet.");
        }
    }

    public static void EnsureVariableTableConfigured(TransactionModuleConfigurationDto configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration.VariableTableName))
        {
            throw new AppException("Transaction retrieval is not configured for this module.");
        }
    }

    public static void EnsureWageDatesPresent(TransactionFilterDto filter)
    {
        if (!filter.WageFrom.HasValue || !filter.WageTo.HasValue)
        {
            throw new AppException("Wage period is required.");
        }
    }

    public static IReadOnlyCollection<string> NormalizeEmployeeCodes(IEnumerable<string>? employeeCodes)
    {
        return (employeeCodes ?? [])
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static void EnsureSelectionEmployees(
        TransactionEntryMode entryMode,
        IReadOnlyCollection<string> employeeCodes)
    {
        if (entryMode == TransactionEntryMode.Selection && employeeCodes.Count == 0)
        {
            throw new AppException("Please select at least one employee for Selection mode.");
        }
    }

    public static void EnsureTransactionSaveRequest(TransactionSaveRequestDto request)
    {
        EnsurePayGroupSelected(request.PayGroupId);

        if (request.WageDateFrom == default || request.WageDateTo == default)
        {
            throw new AppException("Wage period is required.");
        }

        if (request.Rows.Count == 0)
        {
            throw new AppException("No dirty rows were supplied for save.");
        }
    }
}
