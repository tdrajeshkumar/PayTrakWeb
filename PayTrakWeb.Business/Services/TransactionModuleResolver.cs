using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services;

public sealed class TransactionModuleResolver : ITransactionModuleResolver
{
    private readonly IReadOnlyDictionary<TransactionModuleType, TransactionModuleConfigurationDto> _configurations;

    public TransactionModuleResolver(IEnumerable<TransactionModuleConfigurationDto> configurations)
    {
        _configurations = configurations.ToDictionary(config => config.ModuleType);
    }

    public TransactionModuleConfigurationDto Resolve(TransactionModuleType moduleType)
    {
        if (_configurations.TryGetValue(moduleType, out var configuration))
        {
            return configuration;
        }

        throw new AppException($"Transaction module '{moduleType}' is not configured.");
    }
}
