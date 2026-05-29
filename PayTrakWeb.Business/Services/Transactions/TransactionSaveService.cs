using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Operations;
using PayTrakWeb.Business.Dtos.Transactions.Save;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TransactionSaveService : ITransactionSaveService
{
    private readonly ITransactionModuleResolver _moduleResolver;
    private readonly ITransactionSaveValidator _validator;
    private readonly ITransactionAuditBuilder _auditBuilder;
    private readonly IPayrollPeriodLockService _payrollLockService;
    private readonly IEnumerable<ITransactionSaveStrategy> _saveStrategies;
    private readonly ILogger<TransactionSaveService> _logger;

    public TransactionSaveService(
        ITransactionModuleResolver moduleResolver,
        ITransactionSaveValidator validator,
        ITransactionAuditBuilder auditBuilder,
        IPayrollPeriodLockService payrollLockService,
        IEnumerable<ITransactionSaveStrategy> saveStrategies,
        ILogger<TransactionSaveService> logger)
    {
        _moduleResolver = moduleResolver;
        _validator = validator;
        _auditBuilder = auditBuilder;
        _payrollLockService = payrollLockService;
        _saveStrategies = saveStrategies;
        _logger = logger;
    }

    public async Task<TransactionSaveResultDto> SaveAsync(
        TransactionSaveRequestDto request,
        TransactionSaveOperationContextDto operationContext,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var payloadSizeBytes = JsonSerializer.SerializeToUtf8Bytes(request).Length;
        var moduleType = (TransactionModuleType)request.ModuleType;
        var configuration = TransactionServiceGuard.ResolveModule(_moduleResolver, moduleType);
        TransactionServiceGuard.EnsureSupportsGridSave(configuration);
        TransactionServiceGuard.EnsureTransactionSaveRequest(request);

        operationContext.ModuleType = request.ModuleType;
        operationContext.PayGroupId = request.PayGroupId;
        operationContext.RequestedRowCount = request.Rows.Count;

        try
        {
            var locked = await _payrollLockService.IsLockedAsync(
                request.PayGroupId,
                request.WageDateFrom,
                request.WageDateTo);

            if (locked)
            {
                operationContext.Success = false;
                operationContext.FailureReason = "Payroll period is locked.";
                return new TransactionSaveResultDto
                {
                    Success = false,
                    SavedRows = 0,
                    Message = "Payroll period is locked.",
                    RowResults = BuildRowResults(request.Rows, success: false, "Payroll period is locked.")
                };
            }

            var validationErrors = await _validator.ValidateAsync(request, cancellationToken);
            if (validationErrors.Count > 0)
            {
                operationContext.Success = false;
                operationContext.FailureReason = "Save validation failed.";
                _logger.LogWarning(
                    "Transaction save validation failed OperationId={OperationId} ModuleType={ModuleType} PayGroupId={PayGroupId} RequestedRowCount={RequestedRowCount} PayloadSizeBytes={PayloadSizeBytes} ValidationErrorCount={ValidationErrorCount}",
                    operationContext.OperationId,
                    operationContext.ModuleType,
                    operationContext.PayGroupId,
                    operationContext.RequestedRowCount,
                    payloadSizeBytes,
                    validationErrors.Count);

                return new TransactionSaveResultDto
                {
                    Success = false,
                    SavedRows = 0,
                    ValidationErrors = validationErrors,
                    RowResults = BuildValidationRowResults(request.Rows, validationErrors),
                    Message = "Save validation failed."
                };
            }

            var strategy = _saveStrategies.FirstOrDefault(item => item.CanHandle(configuration))
                ?? throw new AppException($"No transaction save strategy is registered for module '{moduleType}'.");

            var result = await strategy.SaveAsync(configuration, request, operationContext, cancellationToken);
            if (result.Success)
            {
                var auditEntries = _auditBuilder.Build(request, operationContext.UserName);
                if (auditEntries.Count > 0)
                {
                    _logger.LogInformation(
                        "Transaction audit entries generated OperationId={OperationId} AuditCount={AuditCount} {@AuditEntries}",
                        operationContext.OperationId,
                        auditEntries.Count,
                        auditEntries);
                }
            }

            operationContext.SavedRowCount = result.SavedRows;
            operationContext.Success = result.Success;
            operationContext.FailureReason = result.Success ? null : result.Message;
            result.RowResults = result.RowResults.Count > 0
                ? result.RowResults
                : BuildRowResults(request.Rows, result.Success, result.Success ? null : result.Message);

            return result;
        }
        catch (Exception ex)
        {
            operationContext.Success = false;
            operationContext.FailureReason = ex.Message;
            _logger.LogError(
                ex,
                "Transaction save failed OperationId={OperationId} ModuleType={ModuleType} PayGroupId={PayGroupId} RequestedRowCount={RequestedRowCount} PayloadSizeBytes={PayloadSizeBytes}",
                operationContext.OperationId,
                operationContext.ModuleType,
                operationContext.PayGroupId,
                operationContext.RequestedRowCount,
                payloadSizeBytes);
            throw;
        }
        finally
        {
            stopwatch.Stop();
            operationContext.DurationMs = stopwatch.ElapsedMilliseconds;

            if (operationContext.Success)
            {
                _logger.LogInformation(
                    "Transaction save completed {@Context} PayloadSizeBytes={PayloadSizeBytes}",
                    operationContext,
                    payloadSizeBytes);
            }
            else
            {
                _logger.LogWarning(
                    "Transaction save completed with failure {@Context} PayloadSizeBytes={PayloadSizeBytes}",
                    operationContext,
                    payloadSizeBytes);
            }
        }
    }

    private static List<TransactionSaveRowResultDto> BuildValidationRowResults(
        IEnumerable<TransactionSaveRowDto> rows,
        IEnumerable<TransactionValidationResultDto> validationErrors)
    {
        var errorMap = validationErrors
            .GroupBy(item => item.RowId ?? string.Empty, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.ErrorMessage).Distinct(StringComparer.Ordinal).ToList(),
                StringComparer.Ordinal);

        return rows
            .Where(row => errorMap.ContainsKey(row.RowId))
            .Select(row => new TransactionSaveRowResultDto
            {
                RowId = row.RowId,
                EmployeeCode = row.EmployeeCode,
                Success = false,
                Errors = errorMap[row.RowId]
            })
            .ToList();
    }

    private static List<TransactionSaveRowResultDto> BuildRowResults(
        IEnumerable<TransactionSaveRowDto> rows,
        bool success,
        string? errorMessage)
    {
        return rows.Select(row => new TransactionSaveRowResultDto
        {
            RowId = row.RowId,
            EmployeeCode = row.EmployeeCode,
            Success = success,
            Errors = success || string.IsNullOrWhiteSpace(errorMessage) ? [] : [errorMessage]
        }).ToList();
    }
}
