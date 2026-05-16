using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TransactionSaveService : ITransactionSaveService
{
    private readonly ITransactionModuleResolver _moduleResolver;
    private readonly ITransactionSaveValidator _validator;
    private readonly IEnumerable<ITransactionSaveStrategy> _saveStrategies;

    public TransactionSaveService(
        ITransactionModuleResolver moduleResolver,
        ITransactionSaveValidator validator,
        IEnumerable<ITransactionSaveStrategy> saveStrategies)
    {
        _moduleResolver = moduleResolver;
        _validator = validator;
        _saveStrategies = saveStrategies;
    }

    public async Task<TransactionSaveResultDto> SaveAsync(
        TransactionSaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var moduleType = (TransactionModuleType)request.ModuleType;
        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, moduleType);
        TransactionServiceGuard.EnsureSupportsGridSave(configuration);
        TransactionServiceGuard.EnsureVariableTableConfigured(configuration);
        TransactionServiceGuard.EnsureTransactionSaveRequest(request);

        var validationErrors = await _validator.ValidateAsync(request, cancellationToken);
        if (validationErrors.Count > 0)
        {
            return new TransactionSaveResultDto
            {
                Success = false,
                SavedRows = 0,
                ValidationErrors = validationErrors,
                Message = "Save validation failed."
            };
        }

        var strategy = _saveStrategies.FirstOrDefault(item => item.CanHandle(configuration))
            ?? throw new AppException($"No transaction save strategy is registered for module '{moduleType}'.");

        return await strategy.SaveAsync(configuration, request, cancellationToken);
    }
}
