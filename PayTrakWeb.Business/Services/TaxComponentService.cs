using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Business.Services;

public class TaxComponentService : ITaxComponentService
{
    private static readonly HashSet<string> AllowedComponentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "E",
        "F",
        "S"
    };

    private readonly ITaxComponentRepository _repository;
    private readonly ILogger<TaxComponentService> _logger;

    public TaxComponentService(
        ITaxComponentRepository repository,
        ILogger<TaxComponentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<TaxComponentDto>> GetAllAsync()
    {
        var models = await _repository.GetAllAsync();
        return models.Select(MapToDto).ToList();
    }

    public async Task<List<TaxComponentDto>> SearchAsync(string search)
    {
        var models = await _repository.SearchAsync(search ?? string.Empty);
        return models.Select(MapToDto).ToList();
    }

    public async Task<TaxComponentDto?> GetByIdAsync(int id)
    {
        var model = await _repository.GetByIdAsync(id);
        return model is null ? null : MapToDto(model);
    }

    public async Task<int> SaveAsync(TaxComponentDto dto)
    {
        await ValidateAsync(dto, isUpdate: false);

        try
        {
            var model = MapToModel(dto);
            model.CreatedOn = DateTime.Now;
            model.CreatedBy = "ADMIN";
            return await _repository.InsertAsync(model);
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Repository exception while saving Tax Component");
            throw;
        }
    }

    public async Task<int> UpdateAsync(TaxComponentDto dto)
    {
        if (dto.Id <= 0)
        {
            _logger.LogWarning("Validation failure while updating Tax Component: missing id");
            throw new AppException("Invalid tax component id");
        }

        await ValidateAsync(dto, isUpdate: true);

        try
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing is null)
            {
                throw new AppException("Tax Component not found");
            }

            var model = MapToModel(dto);
            model.CreatedOn = existing.CreatedOn;
            model.CreatedBy = existing.CreatedBy;
            return await _repository.UpdateAsync(model);
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Repository exception while updating Tax Component {TaxComponentId}", dto.Id);
            throw;
        }
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        if (id <= 0)
        {
            _logger.LogWarning("Validation failure while deleting Tax Component: missing id");
            throw new AppException("Invalid tax component id");
        }

        try
        {
            return await _repository.SoftDeleteAsync(id);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Delete failed for Tax Component {TaxComponentId}: schema prerequisite missing", id);
            throw new AppException("Delete requires the IsDeleted column to be added in TaxComponentMaster.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Repository exception while deleting Tax Component {TaxComponentId}", id);
            throw;
        }
    }

    public Task<bool> IsDuplicateShortNameAsync(string shortName)
    {
        return _repository.ExistsByShortNameAsync(NormalizeText(shortName));
    }

    public Task<bool> IsDuplicateDescriptionAsync(string description)
    {
        return _repository.ExistsByNameAsync(NormalizeText(description));
    }

    private async Task ValidateAsync(TaxComponentDto dto, bool isUpdate)
    {
        dto.ShortName = NormalizeText(dto.ShortName).ToUpperInvariant();
        dto.Name = NormalizeText(dto.Name);
        dto.ComponentType = NormalizeComponentType(dto.ComponentType);
        dto.ComponentValue = NormalizeText(dto.ComponentValue);
        dto.EntryType = NormalizeText(dto.EntryType);
        dto.RoundOffTo = NormalizeText(dto.RoundOffTo);
        dto.Formula = SanitizeFormula(dto.Formula);

        if (string.IsNullOrWhiteSpace(dto.ShortName))
        {
            LogValidationFailure("Short Name is required");
            throw new AppException("Short Name is required");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(dto.ShortName, @"^[A-Za-z_]+$"))
        {
            LogValidationFailure("Short Name allows letters and underscore only");
            throw new AppException("Short Name allows letters and underscore only");
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            LogValidationFailure("Description is required");
            throw new AppException("Description is required");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Name, @"^[A-Za-z0-9_ ]+$"))
        {
            LogValidationFailure("Description allows letters, numbers, spaces and underscore only");
            throw new AppException("Description allows letters, numbers, spaces and underscore only");
        }

        if (string.IsNullOrWhiteSpace(dto.ComponentType))
        {
            LogValidationFailure("Component Type is required");
            throw new AppException("Component Type is required");
        }

        if (!AllowedComponentTypes.Contains(dto.ComponentType))
        {
            LogValidationFailure("Component Type is invalid");
            throw new AppException("Component Type is invalid");
        }

        if (dto.Formula.Length > 2000)
        {
            LogValidationFailure("Formula cannot exceed 2000 characters");
            throw new AppException("Formula cannot exceed 2000 characters");
        }

        if (!string.IsNullOrWhiteSpace(dto.Formula))
        {
            ValidateFormula(dto.Formula);
        }

        if (isUpdate)
        {
            var current = await _repository.GetByIdAsync(dto.Id);
            if (current is null)
            {
                LogValidationFailure("Tax Component not found");
                throw new AppException("Tax Component not found");
            }

            if (!string.Equals(current.ShortName, dto.ShortName, StringComparison.OrdinalIgnoreCase)
                && await _repository.ExistsByShortNameAsync(dto.ShortName))
            {
                LogValidationFailure("Short Name already exists");
                throw new AppException("Short Name already exists");
            }

            if (!string.Equals(current.Name, dto.Name, StringComparison.OrdinalIgnoreCase)
                && await _repository.ExistsByNameAsync(dto.Name))
            {
                LogValidationFailure("Description already exists");
                throw new AppException("Description already exists");
            }
        }
        else
        {
            if (await _repository.ExistsByShortNameAsync(dto.ShortName))
            {
                LogValidationFailure("Short Name already exists");
                throw new AppException("Short Name already exists");
            }

            if (await _repository.ExistsByNameAsync(dto.Name))
            {
                LogValidationFailure("Description already exists");
                throw new AppException("Description already exists");
            }
        }
    }

    private static string NormalizeComponentType(string componentType)
    {
        var normalized = NormalizeText(componentType).ToUpperInvariant();
        return normalized switch
        {
            "EARNINGS" => "E",
            "FORMULA" => "F",
            "STATIC" => "S",
            _ => normalized
        };
    }

    private static string NormalizeText(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    private static string SanitizeFormula(string? value)
    {
        return NormalizeText(value);
    }

    private void ValidateFormula(string formula)
    {
        if (formula.Contains('<') || formula.Contains('>'))
        {
            LogValidationFailure("Formula contains invalid characters");
            throw new AppException("Formula contains invalid characters");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(formula, @"^[A-Za-z0-9_+\-*/() ]*$"))
        {
            LogValidationFailure("Formula contains invalid tokens");
            throw new AppException("Formula contains invalid tokens");
        }

        var balance = 0;
        foreach (var character in formula)
        {
            if (character == '(')
            {
                balance++;
            }
            else if (character == ')')
            {
                balance--;
                if (balance < 0)
                {
                    LogValidationFailure("Formula has unbalanced parentheses");
                    throw new AppException("Formula has unbalanced parentheses");
                }
            }
        }

        if (balance != 0)
        {
            LogValidationFailure("Formula has unbalanced parentheses");
            throw new AppException("Formula has unbalanced parentheses");
        }

        if (System.Text.RegularExpressions.Regex.IsMatch(formula, @"[+\-*/]{2,}"))
        {
            LogValidationFailure("Formula has invalid operator sequence");
            throw new AppException("Formula has invalid operator sequence");
        }
    }

    private void LogValidationFailure(string message)
    {
        _logger.LogWarning("Validation failure in Tax Component: {Message}", message);
    }

    private static TaxComponentDto MapToDto(TaxComponentModel model)
    {
        return new TaxComponentDto
        {
            Id = model.Id,
            Name = model.Name,
            ShortName = model.ShortName,
            ComponentType = NormalizeComponentType(model.ComponentType),
            ComponentValue = model.ComponentValue,
            EntryType = model.EntryType,
            SeqOrder = model.SeqOrder,
            ShowInTaxReg = model.ShowInTaxReg,
            Formula = model.Formula,
            NDeclarationId = model.NDeclarationId,
            IsFormulaReq = model.IsFormulaReq,
            CalculationSequenceOrder = model.CalculationSequenceOrder,
            RoundOffTo = model.RoundOffTo,
            RoundOffValue = model.RoundOffValue,
            TaxAdjustmentChk = model.TaxAdjustmentChk,
            IsDeleted = model.IsDeleted
        };
    }

    private static TaxComponentModel MapToModel(TaxComponentDto dto)
    {
        return new TaxComponentModel
        {
            Id = dto.Id,
            Name = dto.Name,
            ShortName = dto.ShortName,
            ComponentType = dto.ComponentType,
            ComponentValue = dto.ComponentValue,
            EntryType = dto.EntryType,
            SeqOrder = dto.SeqOrder,
            ShowInTaxReg = dto.ShowInTaxReg,
            Formula = dto.Formula,
            NDeclarationId = dto.NDeclarationId,
            IsFormulaReq = dto.IsFormulaReq,
            CalculationSequenceOrder = dto.CalculationSequenceOrder,
            RoundOffTo = dto.RoundOffTo,
            RoundOffValue = dto.RoundOffValue,
            TaxAdjustmentChk = dto.TaxAdjustmentChk,
            IsDeleted = dto.IsDeleted
        };
    }
}
