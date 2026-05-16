using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Services;

public sealed class TransactionSelectionService : ITransactionSelectionService
{
    private readonly ITransactionSelectionRepository _repository;
    private readonly ITransactionModuleResolver _moduleResolver;

    public TransactionSelectionService(
        ITransactionSelectionRepository repository,
        ITransactionModuleResolver moduleResolver)
    {
        _repository = repository;
        _moduleResolver = moduleResolver;
    }

    public async Task<OperationResultDto> SaveAsync(
        TransactionSelectionSaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, request.ModuleType);
        TransactionServiceGuard.EnsureSupportsSaveSelection(configuration);
        TransactionServiceGuard.EnsurePayGroupSelected(request.PayGroupId);

        var employeeCodes = TransactionServiceGuard.NormalizeEmployeeCodes(request.EmployeeCodes);
        if (employeeCodes.Count == 0)
        {
            throw new AppException("Please select at least one employee.");
        }

        await _repository.SaveAsync(
            new TransactionSelectionSaveRequest
            {
                ModuleType = (int)request.ModuleType,
                PayGroupId = request.PayGroupId,
                EmployeeCodes = employeeCodes.ToList()
            },
            cancellationToken);

        return new OperationResultDto
        {
            Success = true,
            Message = $"{employeeCodes.Count} employee selection(s) saved successfully."
        };
    }

    public async Task<List<TransactionEmployeeDto>> LoadAsync(
        TransactionSelectionLoadRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, request.ModuleType);
        TransactionServiceGuard.EnsureSupportsLoadSelection(configuration);
        TransactionServiceGuard.EnsurePayGroupSelected(request.PayGroupId);

        var employees = await _repository.LoadAsync(
            new TransactionSelectionLoadRequest
            {
                ModuleType = (int)request.ModuleType,
                PayGroupId = request.PayGroupId
            },
            cancellationToken);

        return employees.Select(record => new TransactionEmployeeDto
        {
            Id = record.Id,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName,
            IsSelected = record.IsSelected
        }).ToList();
    }

    public async Task<OperationResultDto> ClearAsync(
        TransactionSelectionLoadRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, request.ModuleType);
        TransactionServiceGuard.EnsureSupportsSaveSelection(configuration);
        TransactionServiceGuard.EnsurePayGroupSelected(request.PayGroupId);

        await _repository.ClearAsync(
            new TransactionSelectionLoadRequest
            {
                ModuleType = (int)request.ModuleType,
                PayGroupId = request.PayGroupId
            },
            cancellationToken);

        return new OperationResultDto
        {
            Success = true,
            Message = "Selected employees cleared successfully."
        };
    }

}
