using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Business.Services;

public sealed class TaxSheetHeaderSettingWorkspaceService : ITaxSheetHeaderSettingWorkspaceService
{
    private readonly ITaxSheetHeaderSettingRepository _repository;
    private readonly ILogger<TaxSheetHeaderSettingWorkspaceService> _logger;

    public TaxSheetHeaderSettingWorkspaceService(
        ITaxSheetHeaderSettingRepository repository,
        ILogger<TaxSheetHeaderSettingWorkspaceService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<TaxSheetHeaderSettingWorkspaceDto> BuildAsync()
    {
        var rows = await _repository.GetWorkspaceRowsAsync().ConfigureAwait(false);
        var workspaceVersion = await _repository.GetWorkspaceVersionAsync().ConfigureAwait(false);

        return new TaxSheetHeaderSettingWorkspaceDto
        {
            WorkspaceVersion = workspaceVersion,
            Rows = rows.Select(row => new TaxSheetHeaderSettingRowDto
            {
                TaxColumnName = row.TaxColumnName,
                ComponentType = row.ComponentType,
                SequenceOrder = row.SequenceOrder,
                TaxSheet = row.TaxSheet,
                OneTimeTax = row.OneTimeTax,
                Arrear = row.Arrear
            }).ToList()
        };
    }

    public async Task<OperationResultDto> SaveAsync(
        string workspaceVersion,
        IReadOnlyList<TaxSheetHeaderSettingRowDto> rows,
        string ownerId)
    {
        var currentVersion = await _repository.GetWorkspaceVersionAsync().ConfigureAwait(false);
        if (!string.Equals(currentVersion, workspaceVersion ?? string.Empty, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("This configuration changed since you loaded it. Refresh and try again.");
        }

        var normalized = Normalize(rows);
        await _repository.ReplaceAsync(normalized, string.IsNullOrWhiteSpace(ownerId) ? "-" : ownerId.Trim()).ConfigureAwait(false);

        var activeCount = normalized.Count(row => IsActive(row.TaxSheet, row.OneTimeTax, row.Arrear));
        return new OperationResultDto
        {
            Success = true,
            Message = $"Saved {normalized.Count} tax header row(s), with {activeCount} active ordered row(s)."
        };
    }

    private List<TaxSheetHeaderSettingRecord> Normalize(IReadOnlyList<TaxSheetHeaderSettingRowDto> rows)
    {
        var normalized = new List<TaxSheetHeaderSettingRecord>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var nextSequence = 10m;

        foreach (var row in rows ?? [])
        {
            var taxColumnName = (row.TaxColumnName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(taxColumnName))
            {
                continue;
            }

            var componentType = (row.ComponentType ?? string.Empty).Trim().ToUpperInvariant();
            if (componentType is not ("P" or "T"))
            {
                _logger.LogWarning("Invalid tax-sheet header component type submitted: {ComponentType}", row.ComponentType);
                throw new AppException($"Invalid component type for tax header '{taxColumnName}'.");
            }

            var key = $"{componentType}|{taxColumnName}";
            if (!seen.Add(key))
            {
                throw new AppException($"Duplicate tax header row submitted for '{taxColumnName}' ({componentType}).");
            }

            var active = IsActive(row.TaxSheet, row.OneTimeTax, row.Arrear);
            normalized.Add(new TaxSheetHeaderSettingRecord
            {
                TaxColumnName = taxColumnName,
                ComponentType = componentType,
                SequenceOrder = active ? nextSequence : 0m,
                TaxSheet = row.TaxSheet,
                OneTimeTax = row.OneTimeTax,
                Arrear = row.Arrear
            });

            if (active)
            {
                nextSequence += 10m;
            }
        }

        if (normalized.Count == 0)
        {
            throw new AppException("No tax header rows were submitted.");
        }

        return normalized;
    }

    private static bool IsActive(bool taxSheet, bool oneTimeTax, bool arrear)
    {
        return taxSheet || oneTimeTax || arrear;
    }
}
