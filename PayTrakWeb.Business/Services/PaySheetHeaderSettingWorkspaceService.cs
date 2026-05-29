using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Business.Services;

public sealed class PaySheetHeaderSettingWorkspaceService : IPaySheetHeaderSettingWorkspaceService
{
    private readonly IPayGroupService _payGroupService;
    private readonly IPaySheetHeaderSettingRepository _repository;
    private readonly ILogger<PaySheetHeaderSettingWorkspaceService> _logger;

    public PaySheetHeaderSettingWorkspaceService(
        IPayGroupService payGroupService,
        IPaySheetHeaderSettingRepository repository,
        ILogger<PaySheetHeaderSettingWorkspaceService> logger)
    {
        _payGroupService = payGroupService;
        _repository = repository;
        _logger = logger;
    }

    public async Task<PaySheetHeaderSettingWorkspaceDto> BuildAsync(int payGroupId)
    {
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        var availableColumns = await _repository.GetAvailableColumnsAsync().ConfigureAwait(false);
        var currentSettings = payGroupId > 0
            ? await _repository.GetCurrentSettingsAsync(payGroupId).ConfigureAwait(false)
            : [];

        var lookup = availableColumns.ToDictionary(item => item.ActualColumn, StringComparer.OrdinalIgnoreCase);
        var selected = currentSettings
            .OrderBy(item => item.SequenceNo)
            .Select(item =>
            {
                lookup.TryGetValue(item.ColumnName, out var metadata);
                return new PaySheetHeaderSelectionDto
                {
                    ActualColumn = item.ColumnName,
                    DisplayColumn = metadata?.DisplayColumn
                        ?? (string.IsNullOrWhiteSpace(item.DisplayColumn) ? item.ColumnName : item.DisplayColumn),
                    SequenceNo = item.SequenceNo,
                    IsRequired = item.IsRequired
                };
            })
            .ToList();

        var selectedSet = new HashSet<string>(selected.Select(item => item.ActualColumn), StringComparer.OrdinalIgnoreCase);

        return new PaySheetHeaderSettingWorkspaceDto
        {
            PayGroups = payGroups.Select(item => new PaySheetHeaderPayGroupDto
            {
                Id = item.Id,
                Name = item.Name,
                ShortName = item.ShortName
            }).ToList(),
            AvailableColumns = availableColumns
                .Where(item => !selectedSet.Contains(item.ActualColumn))
                .Select(item => new PaySheetHeaderColumnDto
                {
                    ActualColumn = item.ActualColumn,
                    DisplayColumn = string.IsNullOrWhiteSpace(item.DisplayColumn) ? item.ActualColumn : item.DisplayColumn
                })
                .ToList(),
            SelectedColumns = selected
        };
    }

    public async Task<OperationResultDto> SaveAsync(int payGroupId, IReadOnlyList<PaySheetHeaderSelectionDto> selections, string ownerId)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Select the pay group.");
        }

        var availableColumns = await _repository.GetAvailableColumnsAsync().ConfigureAwait(false);
        var allowedColumns = new HashSet<string>(
            availableColumns.Select(item => item.ActualColumn),
            StringComparer.OrdinalIgnoreCase);

        var normalized = (selections ?? [])
            .Where(item => !string.IsNullOrWhiteSpace(item.ActualColumn))
            .GroupBy(item => item.ActualColumn.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select((group, index) =>
            {
                var selection = group.First();
                return new PaySheetHeaderSettingRecord
                {
                    PayGroupId = payGroupId,
                    ColumnName = selection.ActualColumn.Trim(),
                    DisplayColumn = string.IsNullOrWhiteSpace(selection.DisplayColumn)
                        ? selection.ActualColumn.Trim()
                        : selection.DisplayColumn.Trim(),
                    SequenceNo = index + 1,
                    IsRequired = selection.IsRequired
                };
            })
            .ToList();

        var invalid = normalized.Where(item => !allowedColumns.Contains(item.ColumnName)).Select(item => item.ColumnName).ToList();
        if (invalid.Count > 0)
        {
            _logger.LogWarning("Invalid pay-sheet header columns submitted for pay group {PayGroupId}: {Columns}", payGroupId, string.Join(",", invalid));
            throw new AppException("One or more selected columns are not valid pay-sheet headers.");
        }

        await _repository.ReplaceAsync(payGroupId, normalized, string.IsNullOrWhiteSpace(ownerId) ? "-" : ownerId).ConfigureAwait(false);

        return new OperationResultDto
        {
            Success = true,
            Message = normalized.Count == 0
                ? "Pay sheet header settings cleared successfully."
                : $"Saved {normalized.Count} pay sheet header setting(s) successfully."
        };
    }
}
