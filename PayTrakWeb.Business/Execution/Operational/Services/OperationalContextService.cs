using System.Globalization;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Execution.Operational.Services;

public sealed class OperationalContextService : IOperationalContextService
{
    private readonly IPayGroupService _payGroupService;
    private readonly IOperationalExecutionResolver _resolver;

    public OperationalContextService(
        IPayGroupService payGroupService,
        IOperationalExecutionResolver resolver)
    {
        _payGroupService = payGroupService;
        _resolver = resolver;
    }

    public async Task<OperationalContextResolutionResult> ResolveAsync(
        OperationalContextRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.WorkspaceName))
        {
            throw new AppException("Workspace name is required to resolve operational context.");
        }

        PayGroupDto? payGroup = null;
        if (request.PayGroupId.HasValue && request.PayGroupId.Value > 0)
        {
            payGroup = await _payGroupService.GetByIdAsync(request.PayGroupId.Value).ConfigureAwait(false);
            if (payGroup is null)
            {
                throw new AppException("Pay group not found.");
            }
        }

        var context = new OperationalContext
        {
            WorkspaceName = request.WorkspaceName,
            PayGroupId = request.PayGroupId,
            WagePeriod = new WagePeriodContext
            {
                FromDate = request.WageDateFrom ?? ParsePayGroupDate(payGroup?.WageDateFrom),
                ToDate = request.WageDateTo ?? ParsePayGroupDate(payGroup?.WageDateTo),
                MonthCode = request.MonthCode,
                Year = request.Year
            },
            EmployeeSelection = new EmployeeSelectionContext
            {
                SelectionMode = string.IsNullOrWhiteSpace(request.SelectionMode) ? "All" : request.SelectionMode,
                EmployeeCodes = request.EmployeeCodes
                    .Where(code => !string.IsNullOrWhiteSpace(code))
                    .Select(code => code.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                ActiveState = string.IsNullOrWhiteSpace(request.ActiveState) ? "Active" : request.ActiveState,
                FilterCriteria = new Dictionary<string, object>(request.FilterCriteria, StringComparer.OrdinalIgnoreCase)
            },
            ExecutionMode = request.ExecutionMode,
            Ownership = new SessionOwnershipContext
            {
                OwnerId = request.OwnerId,
                OwnershipKey = request.OwnershipKey
            }
        };

        var definition = _resolver.Resolve(context);
        return new OperationalContextResolutionResult
        {
            Context = context,
            Definition = definition,
            PayGroup = payGroup
        };
    }

    private static DateTime? ParsePayGroupDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmedValue = value.Trim();
        var supportedFormats = new[]
        {
            "dd-MM-yyyy",
            "d-M-yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "dd-MMM-yyyy",
            "d-MMM-yyyy"
        };

        if (DateTime.TryParseExact(
            trimmedValue,
            supportedFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var exactParsed))
        {
            return exactParsed;
        }

        return DateTime.TryParse(trimmedValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed
            : null;
    }
}
