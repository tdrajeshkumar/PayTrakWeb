using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Constants;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Business.Services;

public class ComponentMasterService : IComponentMasterService
{
    private readonly IComponentMasterRepository _repository;
    private readonly ILogger<ComponentMasterService> _logger;

    public ComponentMasterService(
        IComponentMasterRepository repository,
        ILogger<ComponentMasterService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<ComponentGridRowDto>> GetAllAsync()
    {
        var models = await _repository.GetAllAsync();
        return models.Select(MapGridRow).ToList();
    }

    public async Task<List<ComponentGridRowDto>> SearchAsync(string search)
    {
        var models = await _repository.SearchAsync(search ?? string.Empty);
        return models.Select(MapGridRow).ToList();
    }

    public async Task<ComponentMasterDto?> GetByIdAsync(int id)
    {
        var model = await _repository.GetByIdAsync(id);
        return model is null ? null : MapDto(model);
    }

    public async Task<List<PayGroupSelectionDto>> GetPayGroupsAsync(int componentId)
    {
        var models = await _repository.GetPayGroupsAsync(componentId);
        return models.Select(x => new PayGroupSelectionDto
        {
            Id = x.Id,
            Name = x.Name,
            Selected = x.Selected
        }).ToList();
    }

    public Task<IReadOnlyList<LookupItemDto>> GetComponentTypesAsync()
    {
        return GetLookupAsync(_repository.GetComponentTypesAsync());
    }

    public Task<IReadOnlyList<LookupItemDto>> GetDataTypesAsync()
    {
        return GetLookupAsync(_repository.GetDataTypesAsync());
    }

    public Task<IReadOnlyList<LookupItemDto>> GetCalculationTypesAsync()
    {
        return GetLookupAsync(_repository.GetCalculationTypesAsync());
    }

    public async Task<int> SaveAsync(ComponentMasterDto dto)
    {
        await ValidateAsync(dto, false);

        try
        {
            return await _repository.InsertAsync(MapModel(dto));
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Repository exception while saving Component Master");
            throw;
        }
    }

    public async Task<int> UpdateAsync(ComponentMasterDto dto)
    {
        if (dto.Id <= 0)
        {
            _logger.LogWarning("Validation failure while updating Component Master: missing id");
            throw new AppException("Invalid component id");
        }

        await ValidateAsync(dto, true);

        try
        {
            var affected = await _repository.UpdateAsync(MapModel(dto));
            if (affected <= 0)
            {
                throw new AppException("Component not found");
            }

            return affected;
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Repository exception while updating Component Master {ComponentId}", dto.Id);
            throw;
        }
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        if (id <= 0)
        {
            _logger.LogWarning("Validation failure while deleting Component Master: missing id");
            throw new AppException("Invalid component id");
        }

        try
        {
            return await _repository.SoftDeleteAsync(id);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Delete failed for Component Master {ComponentId}: schema prerequisite missing", id);
            throw new AppException("Delete requires the IsDeleted column to be added in ComponentMaster.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Repository exception while deleting Component Master {ComponentId}", id);
            throw;
        }
    }

    private async Task ValidateAsync(ComponentMasterDto dto, bool isUpdate)
    {
        Normalize(dto);

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            FailValidation("Name is required");
        }

        if (string.IsNullOrWhiteSpace(dto.ShortName))
        {
            FailValidation("Short Name is required");
        }

        if (dto.ShortName.Contains(' '))
        {
            FailValidation("Short Name should not contain spaces");
        }

        if (dto.ComponentTypeId <= 0)
        {
            FailValidation("Component Type is required");
        }

        if (dto.DataTypeId <= 0)
        {
            FailValidation("Data Type is required");
        }

        if (dto.CalculationTypeId <= 0)
        {
            FailValidation("Calculation Type is required");
        }

        if (!dto.SequenceOrder.HasValue)
        {
            FailValidation("Sequence Order is required");
        }

        if (!dto.RoundOffValue.HasValue)
        {
            FailValidation("Round Off Value is required");
        }

        if (dto.RoundOffValue.HasValue && dto.RoundOffValue.Value > 255)
        {
            FailValidation("Round Off Value is invalid");
        }

        if (string.IsNullOrWhiteSpace(dto.RoundOffTo))
        {
            FailValidation("Round Off To is required");
        }

        var isFormula = dto.CalculationTypeId == ComponentMasterLookupConstants.CalculationType.Formula;
        var isFixed = dto.CalculationTypeId == ComponentMasterLookupConstants.CalculationType.Fixed;
        var disablesProRata =
            dto.CalculationTypeId == ComponentMasterLookupConstants.CalculationType.Formula
            || dto.CalculationTypeId == ComponentMasterLookupConstants.CalculationType.Variable;
        var isBooleanOrString =
            dto.DataTypeId == ComponentMasterLookupConstants.DataType.Boolean
            || dto.DataTypeId == ComponentMasterLookupConstants.DataType.String;

        if (disablesProRata)
        {
            dto.ProRata = false;
            dto.Arrears = false;
        }
        else if (!dto.ProRata && !dto.Arrears)
        {
            FailValidation("Select Pro-rata or Arrears");
        }

        if (isFixed && dto.ComponentTypeId == ComponentMasterLookupConstants.ComponentType.Earning)
        {
            if (!dto.Esi)
            {
                FailValidation("ESI must be checked for Fixed Earning");
            }
        }
        else
        {
            dto.Esi = false;
        }

        if (isBooleanOrString)
        {
            dto.ProRata = false;
            dto.Arrears = false;
            dto.ShowInPaySlip = false;
            dto.AffectedByUnpaid = false;
            dto.AffectedByHalfPaid = false;
            dto.AffectedByQtrPaid = false;
            dto.TakenForEncash = false;
        }
        else if (isFixed && dto.ComponentTypeId != ComponentMasterLookupConstants.ComponentType.Others)
        {
            if (!dto.ShowInPaySlip
                && !dto.AffectedByUnpaid
                && !dto.AffectedByHalfPaid
                && !dto.AffectedByQtrPaid
                && !dto.TakenForEncash)
            {
                FailValidation("Select payroll behavior flags");
            }
        }

        if (!isFormula)
        {
            dto.IsFormulaMultiPayGroup = false;
            dto.Formula = string.Empty;
        }
        else
        {
            ValidateFormula(dto.Formula);
        }

        if (dto.PayGroupIds.Count == 0)
        {
            FailValidation("Select at least one Pay Group");
        }

        if (await _repository.ExistsByNameAsync(dto.Name, isUpdate ? dto.Id : 0))
        {
            FailValidation("Name already exists");
        }

        if (await _repository.ExistsByShortNameAsync(dto.ShortName, isUpdate ? dto.Id : 0))
        {
            FailValidation("Short Name already exists");
        }
    }

    private static void Normalize(ComponentMasterDto dto)
    {
        dto.Name = dto.Name?.Trim() ?? string.Empty;
        dto.ShortName = dto.ShortName?.Trim().ToUpperInvariant() ?? string.Empty;
        dto.GLCode = dto.GLCode?.Trim() ?? string.Empty;
        dto.Formula = dto.Formula?.Trim() ?? string.Empty;
        dto.ListValues = dto.ListValues?.Trim() ?? string.Empty;
        dto.RoundOffTo = (dto.RoundOffTo?.Trim() ?? string.Empty).ToUpperInvariant();
        dto.PayGroupIds = dto.PayGroupIds.Where(id => id > 0).Distinct().ToList();
    }

    private void ValidateFormula(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
        {
            return;
        }

        if (formula.Length > 2000)
        {
            FailValidation("Formula cannot exceed 2000 characters");
        }

        if (formula.Contains('<') || formula.Contains('>'))
        {
            FailValidation("Formula contains invalid characters");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(formula, @"^[A-Za-z0-9_+\-*/() ]*$"))
        {
            FailValidation("Formula contains invalid tokens");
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
                    FailValidation("Formula has unbalanced parentheses");
                }
            }
        }

        if (balance != 0)
        {
            FailValidation("Formula has unbalanced parentheses");
        }

        if (System.Text.RegularExpressions.Regex.IsMatch(formula, @"[+\-*/]{2,}"))
        {
            FailValidation("Formula has invalid operator sequence");
        }
    }

    private void FailValidation(string message)
    {
        _logger.LogWarning("Validation failure in Component Master: {Message}", message);
        throw new AppException(message);
    }

    private static ComponentGridRowDto MapGridRow(ComponentGridRowModel model)
    {
        return new ComponentGridRowDto
        {
            Id = model.Id,
            Name = model.Name,
            ShortName = model.ShortName,
            GLCode = model.GLCode,
            ProRata = model.ProRata,
            Arrears = model.Arrears,
            Formula = model.Formula,
            ListValues = model.ListValues,
            SequenceOrder = model.SequenceOrder,
            ShowInPayReg = model.ShowInPayReg,
            AbstractCtc = model.AbstractCtc,
            Esi = model.Esi,
            RoundOffTo = model.RoundOffTo,
            RoundOffValue = model.RoundOffValue,
            CarryForward = model.CarryForward,
            ShowInPaySlip = model.ShowInPaySlip,
            AffectedByUnpaid = model.AffectedByUnpaid,
            AffectedByHalfPaid = model.AffectedByHalfPaid,
            AffectedByQtrPaid = model.AffectedByQtrPaid,
            TakenForEncash = model.TakenForEncash,
            ChkImport = model.ChkImport,
            IsFormulaMultiPayGroup = model.IsFormulaMultiPayGroup,
            ComponentType = model.ComponentType
        };
    }

    private static ComponentMasterDto MapDto(ComponentMasterModel model)
    {
        return new ComponentMasterDto
        {
            Id = model.Id,
            Name = model.Name,
            ShortName = model.ShortName,
            GLCode = model.GLCode,
            ProRata = model.ProRata,
            Arrears = model.Arrears,
            ComponentTypeId = model.ComponentTypeId,
            DataTypeId = model.DataTypeId,
            CalculationTypeId = model.CalculationTypeId,
            Formula = model.Formula,
            ListValues = model.ListValues,
            SequenceOrder = model.SequenceOrder,
            ShowInPayReg = model.ShowInPayReg,
            AbstractCtc = model.AbstractCtc,
            Esi = model.Esi,
            RoundOffTo = model.RoundOffTo,
            RoundOffValue = model.RoundOffValue,
            CarryForward = model.CarryForward,
            ShowInPaySlip = model.ShowInPaySlip,
            AffectedByUnpaid = model.AffectedByUnpaid,
            AffectedByHalfPaid = model.AffectedByHalfPaid,
            AffectedByQtrPaid = model.AffectedByQtrPaid,
            TakenForEncash = model.TakenForEncash,
            ChkImport = model.ChkImport,
            IsFormulaMultiPayGroup = model.IsFormulaMultiPayGroup,
            PayGroupIds = model.PayGroupIds
        };
    }

    private static ComponentMasterModel MapModel(ComponentMasterDto dto)
    {
        return new ComponentMasterModel
        {
            Id = dto.Id,
            Name = dto.Name,
            ShortName = dto.ShortName,
            GLCode = dto.GLCode,
            ProRata = dto.ProRata,
            Arrears = dto.Arrears,
            ComponentTypeId = dto.ComponentTypeId,
            DataTypeId = dto.DataTypeId,
            CalculationTypeId = dto.CalculationTypeId,
            Formula = dto.Formula,
            ListValues = dto.ListValues,
            SequenceOrder = dto.SequenceOrder,
            ShowInPayReg = dto.ShowInPayReg,
            AbstractCtc = dto.AbstractCtc,
            Esi = dto.Esi,
            RoundOffTo = dto.RoundOffTo,
            RoundOffValue = dto.RoundOffValue,
            CarryForward = dto.CarryForward,
            ShowInPaySlip = dto.ShowInPaySlip,
            AffectedByUnpaid = dto.AffectedByUnpaid,
            AffectedByHalfPaid = dto.AffectedByHalfPaid,
            AffectedByQtrPaid = dto.AffectedByQtrPaid,
            TakenForEncash = dto.TakenForEncash,
            ChkImport = dto.ChkImport,
            IsFormulaMultiPayGroup = dto.IsFormulaMultiPayGroup,
            PayGroupIds = dto.PayGroupIds
        };
    }

    private static async Task<IReadOnlyList<LookupItemDto>> GetLookupAsync(Task<IReadOnlyList<LookupItemModel>> sourceTask)
    {
        var source = await sourceTask;
        return source.Select(x => new LookupItemDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
    }
}
