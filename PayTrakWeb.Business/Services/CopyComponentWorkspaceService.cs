using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Services;

public sealed class CopyComponentWorkspaceService : ICopyComponentWorkspaceService
{
    private readonly IPayGroupService _payGroupService;
    private readonly IPayGroupRepository _payGroupRepository;
    private readonly ILogger<CopyComponentWorkspaceService> _logger;

    public CopyComponentWorkspaceService(
        IPayGroupService payGroupService,
        IPayGroupRepository payGroupRepository,
        ILogger<CopyComponentWorkspaceService> logger)
    {
        _payGroupService = payGroupService;
        _payGroupRepository = payGroupRepository;
        _logger = logger;
    }

    public async Task<CopyComponentWorkspaceDto> BuildAsync(int sourcePayGroupId, int targetPayGroupId)
    {
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        var sourceComponents = sourcePayGroupId > 0
            ? await _payGroupService.GetMappedComponentsAsync(sourcePayGroupId).ConfigureAwait(false)
            : [];
        var targetComponents = targetPayGroupId > 0
            ? await _payGroupService.GetMappedComponentsAsync(targetPayGroupId).ConfigureAwait(false)
            : [];

        var sourceIds = new HashSet<int>(sourceComponents.Select(item => item.Id));
        var targetIds = new HashSet<int>(targetComponents.Select(item => item.Id));

        return new CopyComponentWorkspaceDto
        {
            PayGroups = payGroups.Select(item => new CopyComponentPayGroupDto
            {
                Id = item.Id,
                Name = item.Name,
                ShortName = item.ShortName
            }).ToList(),
            SourceComponents = sourceComponents
                .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
                .Select(MapItem)
                .ToList(),
            SelectedComponentIds = sourceIds.Intersect(targetIds).OrderBy(item => item).ToList(),
            TargetOnlyComponents = targetComponents
                .Where(item => !sourceIds.Contains(item.Id))
                .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
                .Select(MapItem)
                .ToList()
        };
    }

    public async Task<OperationResultDto> SaveAsync(int sourcePayGroupId, int targetPayGroupId, IReadOnlyList<int> selectedComponentIds)
    {
        if (sourcePayGroupId <= 0)
        {
            throw new AppException("Select the source pay group.");
        }

        if (targetPayGroupId <= 0)
        {
            throw new AppException("Select the target pay group.");
        }

        if (sourcePayGroupId == targetPayGroupId)
        {
            throw new AppException("Source and target pay groups must be different.");
        }

        var sourceComponents = await _payGroupService.GetMappedComponentsAsync(sourcePayGroupId).ConfigureAwait(false);
        if (sourceComponents.Count == 0)
        {
            throw new AppException("The source pay group does not have any mapped components to copy.");
        }

        var allowedIds = new HashSet<int>(sourceComponents.Select(item => item.Id));
        var selectedIds = (selectedComponentIds ?? [])
            .Where(item => item > 0)
            .Distinct()
            .ToList();

        var invalidIds = selectedIds.Where(item => !allowedIds.Contains(item)).ToList();
        if (invalidIds.Count > 0)
        {
            _logger.LogWarning(
                "Copy component selection contained invalid ids for source pay group {SourcePayGroupId}: {InvalidIds}",
                sourcePayGroupId,
                string.Join(",", invalidIds));
            throw new AppException("One or more selected components are not available in the source pay group.");
        }

        await _payGroupRepository.ReplaceMappingsAsync(targetPayGroupId, selectedIds).ConfigureAwait(false);

        return new OperationResultDto
        {
            Success = true,
            Message = selectedIds.Count == 0
                ? "Target pay group component assignments cleared successfully."
                : $"Copied {selectedIds.Count} component assignment(s) to the target pay group."
        };
    }

    private static CopyComponentItemDto MapItem(ComponentDto item)
    {
        return new CopyComponentItemDto
        {
            Id = item.Id,
            Name = item.Name,
            ShortName = item.ShortName
        };
    }
}
