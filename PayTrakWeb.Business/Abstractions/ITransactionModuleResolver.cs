using PayTrakWeb.Business.Dtos.Transactions;

namespace PayTrakWeb.Business.Abstractions;

public interface ITransactionModuleResolver
{
    TransactionModuleConfigurationDto Resolve(TransactionModuleType moduleType);
}
