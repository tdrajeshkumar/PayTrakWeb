using System.Data;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Business.Services;

public class PayGroupService : IPayGroupService
{
    private readonly IPayGroupRepository _repository;

    public PayGroupService(IPayGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PayGroupDto>> GetAllAsync()
    {
        var dt = await _repository.GetAllAsync();

        List<PayGroupDto> list = new();

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new PayGroupDto
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = row["Name"].ToString() ?? string.Empty,
                ShortName = row["ShortName"].ToString() ?? string.Empty
            });
        }

        return list;
    }

    public async Task<List<PayGroupDto>> SearchAsync(string search)
    {
        var dt = await _repository.SearchAsync(search);

        List<PayGroupDto> list = new();

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new PayGroupDto
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = row["Name"].ToString() ?? string.Empty,
                ShortName = row["ShortName"].ToString() ?? string.Empty
            });
        }

        return list;
    }

    public async Task<PayGroupDto?> GetByIdAsync(int id)
    {
        var model = await _repository.GetByIdAsync(id);

        if (model == null)
        {
            return null;
        }

        return new PayGroupDto
        {
            Id = model.Id,
            Name = model.Name,
            ShortName = model.ShortName,
            WageDateFrom = model.WageDateFrom,
            WageDateTo = model.WageDateTo,
            AttDateFrom = model.AttDateFrom,
            AttDateTo = model.AttDateTo,
            WageCalType = model.WageCalType,
            FixedDays = model.FixedDays,
            ProcessMonth = model.ProcessMonth
        };
    }

    public async Task<List<ComponentDto>> GetAllComponentsAsync()
    {
        var components = await _repository.GetAllComponentsAsync();

        return components.Select(x => new ComponentDto
        {
            Id = x.Id,
            Name = x.Name,
            ShortName = x.ShortName
        }).ToList();
    }

    public async Task<List<ComponentDto>> GetMappedComponentsAsync(int payGroupId)
    {
        var components = await _repository.GetMappedComponentsAsync(payGroupId);

        return components.Select(c => new ComponentDto
        {
            Id = c.Id,
            Name = c.Name,
            ShortName = c.ShortName
        }).ToList();
    }

    public async Task<OperationResultDto> SaveAsync(PayGroupDto dto)
    {
        var validation = Validate(dto);

        if (!validation.Success)
        {
            return validation;
        }

        var model = new PayGroupModel
        {
            Id = dto.Id,
            Name = dto.Name,
            ShortName = dto.ShortName,
            WageDateFrom = dto.WageDateFrom,
            WageDateTo = dto.WageDateTo,
            AttDateFrom = dto.AttDateFrom,
            AttDateTo = dto.AttDateTo,
            WageCalType = dto.WageCalType,
            FixedDays = dto.FixedDays,
            ProcessMonth = dto.ProcessMonth
        };

        int payGroupId = await _repository.SaveAsync(model);

        await _repository.DeleteMappingsAsync(payGroupId);

        foreach (var componentId in dto.ComponentIds)
        {
            await _repository.InsertMappingAsync(payGroupId, componentId);
        }

        return new OperationResultDto
        {
            Success = true,
            Message = "PayGroup saved successfully"
        };
    }

    private OperationResultDto Validate(PayGroupDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return new OperationResultDto
            {
                Success = false,
                Message = "Name is required"
            };
        }

        if (string.IsNullOrWhiteSpace(dto.ShortName))
        {
            return new OperationResultDto
            {
                Success = false,
                Message = "Short Name is required"
            };
        }

        if (string.IsNullOrWhiteSpace(dto.ProcessMonth))
        {
            return new OperationResultDto
            {
                Success = false,
                Message = "Process Month is required"
            };
        }

        if (string.IsNullOrWhiteSpace(dto.WageCalType))
        {
            return new OperationResultDto
            {
                Success = false,
                Message = "Wage Calculation Type is required"
            };
        }

        return new OperationResultDto
        {
            Success = true
        };
    }
}
