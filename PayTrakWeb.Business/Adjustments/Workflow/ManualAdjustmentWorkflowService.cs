using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Adjustments.Contracts;
using PayTrakWeb.Business.Adjustments.Models;
using PayTrakWeb.Business.Imports.AdjustmentImports;
using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Adjustments;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Adjustments;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Adjustments.Workflow;

public sealed class ManualAdjustmentWorkflowService : IManualAdjustmentWorkflowService
{
    private readonly IAdjustmentComponentMetadataProvider _componentMetadataProvider;
    private readonly IAdjustmentImportReferenceRepository _referenceRepository;
    private readonly IManualAdjustmentRepository _manualAdjustmentRepository;
    private readonly IAdjustmentWorkflowAuditRepository _auditRepository;
    private readonly ILogger<ManualAdjustmentWorkflowService> _logger;

    public ManualAdjustmentWorkflowService(
        IAdjustmentComponentMetadataProvider componentMetadataProvider,
        IAdjustmentImportReferenceRepository referenceRepository,
        IManualAdjustmentRepository manualAdjustmentRepository,
        IAdjustmentWorkflowAuditRepository auditRepository,
        ILogger<ManualAdjustmentWorkflowService> logger)
    {
        _componentMetadataProvider = componentMetadataProvider;
        _referenceRepository = referenceRepository;
        _manualAdjustmentRepository = manualAdjustmentRepository;
        _auditRepository = auditRepository;
        _logger = logger;
    }

    public async Task<CreateManualAdjustmentResult> CreateAsync(
        CreateManualAdjustmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        EnsureBaseRequest(request);

        var draft = new ManualAdjustmentReviewRow
        {
            EmployeeCode = request.EmployeeCode.Trim(),
            ComponentCode = request.ComponentCode.Trim().ToUpperInvariant(),
            ComponentName = string.Empty,
            Amount = request.Amount,
            Remarks = request.Remarks,
            SourceType = AdjustmentSourceType.Manual
        };

        await WriteAuditAsync(operationId, request, "ManualAdjustmentCreated", "Manual adjustment draft created.", cancellationToken).ConfigureAwait(false);

        return new CreateManualAdjustmentResult
        {
            Status = AdjustmentStatus.Draft,
            Draft = draft
        };
    }

    public async Task<ValidateManualAdjustmentResult> ValidateAsync(
        ValidateManualAdjustmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        EnsureBaseRequest(request);
        var result = await ValidateCoreAsync(request, cancellationToken).ConfigureAwait(false);
        var actionName = result.IsValid ? "ManualAdjustmentValidated" : "ManualAdjustmentRejected";
        var details = result.IsValid
            ? "Manual adjustment validated and ready for review."
            : string.Join(" | ", result.Errors);
        await WriteAuditAsync(operationId, request, actionName, details, cancellationToken).ConfigureAwait(false);
        return result;
    }

    public async Task<CommitManualAdjustmentResult> CommitAsync(
        CommitManualAdjustmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        EnsureBaseRequest(request);
        var validation = await ValidateCoreAsync(request, cancellationToken).ConfigureAwait(false);
        if (!validation.IsValid)
        {
            await WriteAuditAsync(operationId, request, "ManualAdjustmentRejected", string.Join(" | ", validation.Errors), cancellationToken).ConfigureAwait(false);
            return new CommitManualAdjustmentResult
            {
                Status = AdjustmentStatus.Rejected,
                Success = false,
                Errors = validation.Errors,
                Review = validation.Review
            };
        }

        try
        {
            var payDate = new DateTime(request.WageYear, request.WageMonth, DateTime.DaysInMonth(request.WageYear, request.WageMonth));
            var committedRows = await _manualAdjustmentRepository.CommitAsync(
                request.WageMonth,
                request.WageYear,
                payDate,
                [new ManualAdjustmentCommitRecord
                {
                    EmployeeCode = validation.Review.EmployeeCode,
                    ComponentCode = validation.Review.ComponentCode,
                    ComponentDescription = validation.Review.ComponentName,
                    Amount = validation.Review.Amount,
                    Remarks = validation.Review.Remarks,
                    CreatedBy = request.UserName.Trim(),
                    CreatedOn = DateTime.UtcNow
                }],
                operationId,
                cancellationToken).ConfigureAwait(false);

            await WriteAuditAsync(operationId, request, "ManualAdjustmentCommitted", "Manual adjustment committed successfully.", cancellationToken).ConfigureAwait(false);
            _logger.LogInformation(
                "Manual adjustment committed. EmployeeCode: {EmployeeCode}, ComponentCode: {ComponentCode}, Amount: {Amount}",
                request.EmployeeCode,
                request.ComponentCode,
                request.Amount);

            return new CommitManualAdjustmentResult
            {
                Status = AdjustmentStatus.Committed,
                Success = true,
                CommittedRows = committedRows,
                Review = validation.Review
            };
        }
        catch (Exception ex) when (ex is AppException or DataAccessException)
        {
            await WriteAuditAsync(operationId, request, "ManualAdjustmentRejected", ex.Message, cancellationToken).ConfigureAwait(false);
            _logger.LogWarning(
                ex,
                "Manual adjustment rejected EmployeeCode={EmployeeCode} ComponentCode={ComponentCode} PayGroupId={PayGroupId}",
                request.EmployeeCode,
                request.ComponentCode,
                request.PayGroupId);

            return new CommitManualAdjustmentResult
            {
                Status = AdjustmentStatus.Rejected,
                Success = false,
                Errors = [ex.Message],
                Review = validation.Review
            };
        }
    }

    private async Task<ValidateManualAdjustmentResult> ValidateCoreAsync(
        ManualAdjustmentRequestBase request,
        CancellationToken cancellationToken)
    {
        var errors = new List<string>();
        var employeeCode = request.EmployeeCode.Trim();
        var componentCode = request.ComponentCode.Trim().ToUpperInvariant();
        var employeeDetails = await _referenceRepository.GetEmployeeDetailsLookupAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
        employeeDetails.TryGetValue(employeeCode, out var employee);

        var context = new AdjustmentImportContext
        {
            SessionId = Guid.Empty,
            PayGroupId = request.PayGroupId,
            WageMonth = request.WageMonth,
            WageYear = request.WageYear,
            ImportType = AdjustmentWorkspaceTypeMapper.ToImportAdjustmentType(request.WorkspaceType),
            UserName = request.UserName
        };

        var components = await _componentMetadataProvider.GetComponentsAsync(context, cancellationToken).ConfigureAwait(false);
        var component = components.FirstOrDefault(item => string.Equals(item.ComponentCode, componentCode, StringComparison.OrdinalIgnoreCase));

        if (employee is null)
        {
            errors.Add("Employee code is not part of the selected pay group.");
        }

        if (component is null)
        {
            errors.Add("Component code is not eligible for this pay group.");
        }

        if (component is not null && request.Amount < 0 && !component.AllowNegative)
        {
            errors.Add("Negative amounts are not allowed for the selected component.");
        }

        string? conflictReason = null;
        if (employee is not null && component is not null)
        {
            var existing = await _referenceRepository.GetExistingAdjustmentsAsync(
                request.WageMonth,
                request.WageYear,
                [employeeCode],
                [component.ComponentCode],
                cancellationToken).ConfigureAwait(false);

            var match = existing.FirstOrDefault();
            if (match is not null)
            {
                if (match.Amount == request.Amount)
                {
                    conflictReason = "An identical adjustment is already committed for this employee, component, and period.";
                }
                else
                {
                    conflictReason = "A different adjustment amount is already committed for this employee, component, and period.";
                }

                errors.Add(conflictReason);
            }
        }

        var review = new ManualAdjustmentReviewRow
        {
            EmployeeCode = employeeCode,
            EmployeeName = employee?.EmployeeName ?? string.Empty,
            ComponentCode = componentCode,
            ComponentName = component?.ComponentName ?? string.Empty,
            Amount = request.Amount,
            Remarks = request.Remarks,
            SourceType = AdjustmentSourceType.Manual,
            HasConflict = !string.IsNullOrWhiteSpace(conflictReason),
            ConflictReason = conflictReason
        };

        return new ValidateManualAdjustmentResult
        {
            Status = errors.Count == 0 ? AdjustmentStatus.Validated : AdjustmentStatus.Rejected,
            IsValid = errors.Count == 0,
            Errors = errors,
            Review = review
        };
    }

    private static void EnsureBaseRequest(ManualAdjustmentRequestBase request)
    {
        if (request.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group.");
        }

        if (request.WageMonth is < 1 or > 12 || request.WageYear <= 0)
        {
            throw new AppException("Choose a valid wage month and year.");
        }

        if (string.IsNullOrWhiteSpace(request.EmployeeCode))
        {
            throw new AppException("Enter an employee code.");
        }

        if (string.IsNullOrWhiteSpace(request.ComponentCode))
        {
            throw new AppException("Enter a component code.");
        }

        if (string.IsNullOrWhiteSpace(request.UserName))
        {
            throw new AppException("The current user identity is required.");
        }
    }

    private Task WriteAuditAsync(
        Guid operationId,
        ManualAdjustmentRequestBase request,
        string actionName,
        string details,
        CancellationToken cancellationToken)
    {
        return _auditRepository.WriteAsync(new AdjustmentWorkflowAuditRecord
        {
            OperationId = operationId,
            PayGroupId = request.PayGroupId,
            WageMonth = request.WageMonth,
            WageYear = request.WageYear,
            EmployeeCode = request.EmployeeCode.Trim(),
            ComponentCode = request.ComponentCode.Trim().ToUpperInvariant(),
            Amount = request.Amount,
            Remarks = request.Remarks,
            ActionName = actionName,
            ActionBy = request.UserName.Trim(),
            Details = details
        }, cancellationToken);
    }
}
