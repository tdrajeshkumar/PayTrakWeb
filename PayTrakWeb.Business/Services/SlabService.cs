using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.Business.Services;

public sealed class SlabService : ISlabService
{
    private readonly ISlabRepository _slabRepository;
    private readonly ILogger<SlabService> _logger;

    public SlabService(
        ISlabRepository slabRepository,
        ILogger<SlabService> logger)
    {
        _slabRepository = slabRepository;
        _logger = logger;
    }

    public async Task<SlabDto> BuildInitialModelAsync(CancellationToken cancellationToken = default)
    {
        var dto = new SlabDto();
        dto.SlabDetails.Add(new SlabDetailDto());

        var ptLocations = await _slabRepository.GetPtLocationsAsync(cancellationToken);
        dto.PTLocations = ToSelectList(ptLocations);
        dto.Months = BuildMonthList();
        dto.SlabTypes = BuildLegacySlabTypeList();
        dto.PurposeList = BuildPurposeList();
        dto.EmployeeStatuses = BuildEmployeeStatusList();

        return dto;
    }

    public async Task<SlabDto> GetByShortNameAsync(string shortName, CancellationToken cancellationToken = default)
    {
        var model = await _slabRepository.GetSlabByShortNameAsync(shortName, cancellationToken);
        var dto = await BuildInitialModelAsync(cancellationToken);

        if (model is null)
        {
            return dto;
        }

        dto.Id = model.Id;
        dto.PTLocationId = model.PTLocationId;
        dto.Name = model.Name;
        dto.ShortName = model.ShortName;
        dto.SlabType = model.SlabType;
        dto.Month1 = model.Month1;
        dto.Month2 = model.Month2;
        dto.Purpose = model.Purpose;
        dto.SlabDetails = model.SlabDetails.Select(MapDetailDto).ToList();

        if (dto.SlabDetails.Count == 0)
        {
            dto.SlabDetails.Add(new SlabDetailDto());
        }

        return dto;
    }

    public IReadOnlyList<string> Validate(SlabDto dto)
    {
        var errors = new List<string>();

        if (!dto.SlabDetails.Any(x => !x.IsToBeDeleted))
        {
            errors.Add("At least one slab detail required.");
        }

        foreach (var row in dto.SlabDetails.Where(x => !x.IsToBeDeleted))
        {
            if (row.Lower > row.Higher)
            {
                errors.Add("Lower cannot exceed Higher.");
            }

            if (row.MinAge > row.MaxAge)
            {
                errors.Add("MinAge cannot exceed MaxAge.");
            }
        }

        var ordered = dto.SlabDetails
            .Where(x => !x.IsToBeDeleted)
            .OrderBy(x => x.Lower)
            .ToList();

        for (var index = 0; index < ordered.Count - 1; index += 1)
        {
            if (ordered[index].Higher >= ordered[index + 1].Lower)
            {
                errors.Add("Slab ranges overlap.");
                break;
            }
        }

        return errors;
    }

    public async Task<bool> SaveAsync(SlabDto dto, CancellationToken cancellationToken = default)
    {
        var savedId = await _slabRepository.SaveAsync(MapFormModel(dto), cancellationToken);
        return savedId > 0;
    }

    public async Task<IReadOnlyList<SlabSearchDto>> GetAllRecordsAsync(CancellationToken cancellationToken = default)
    {
        var records = await _slabRepository.SearchSlabsAsync(null, cancellationToken);
        return records.Select(MapSearchDto).ToList();
    }

    public async Task<IReadOnlyList<SlabSearchDto>> SearchRecordsAsync(string searchText, CancellationToken cancellationToken = default)
    {
        var records = await _slabRepository.SearchSlabsAsync(searchText, cancellationToken);
        return records.Select(MapSearchDto).ToList();
    }

    public async Task<IReadOnlyList<LookupItemDto>> GetSlabTypesAsync(CancellationToken cancellationToken = default)
    {
        var slabTypes = await _slabRepository.GetSlabTypesAsync(cancellationToken);
        return slabTypes
            .Select(item => new LookupItemDto
            {
                Id = item.Id,
                Name = item.Name
            })
            .ToList();
    }

    public async Task<IReadOnlyList<SlabSearchResultDto>> SearchAsync(string? shortName, CancellationToken cancellationToken = default)
    {
        var records = await _slabRepository.SearchSlabsAsync(shortName, cancellationToken);
        return records.Select(item => new SlabSearchResultDto
        {
            Id = item.Id,
            ShortName = item.ShortName,
            SlabTypeName = item.SlabTypeName,
            Gender = item.Gender,
            RangeCount = item.RangeCount
        }).ToList();
    }

    public async Task<SlabDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var slab = await _slabRepository.GetSlabByIdAsync(id, cancellationToken);
        if (slab is null)
        {
            return null;
        }

        return new SlabDetailDto
        {
            Id = slab.Id,
            SlabId = slab.Id,
            ShortName = slab.ShortName,
            SlabTypeId = MapSlabTypeToId(slab.SlabType),
            Gender = ResolveGender(slab.SlabDetails),
            Ranges = slab.SlabDetails
                .Where(detail => !detail.IsToBeDeleted)
                .Select(detail => new SlabRangeDto
                {
                    Lower = detail.Lower,
                    Upper = detail.Higher,
                    Value = detail.Value
                })
                .ToList()
        };
    }

    public async Task<int> SaveAsync(SlabSaveRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request.Ranges is null || request.Ranges.Count == 0)
        {
            throw new AppException("At least one slab range is required.");
        }

        if (request.Ranges.Any(range => range.Upper < range.Lower))
        {
            throw new AppException("Upper range must be greater than or equal to lower range.");
        }

        SlabMasterModel model;

        if (request.Id > 0)
        {
            model = await _slabRepository.GetSlabByIdAsync(request.Id, cancellationToken)
                ?? throw new AppException("Requested slab was not found.");

            model = new SlabMasterModel
            {
                Id = model.Id,
                PTLocationId = model.PTLocationId,
                Name = model.Name,
                ShortName = request.ShortName.Trim(),
                SlabType = MapSlabTypeFromId(request.SlabTypeId),
                Month1 = model.Month1,
                Month2 = model.Month2,
                Purpose = model.Purpose,
                SlabDetails = request.Ranges.Select(range => new SlabMasterDetailModel
                {
                    Lower = range.Lower,
                    Higher = range.Upper,
                    PAge = 0,
                    Value = range.Value,
                    Gender = request.Gender ?? string.Empty,
                    MinAge = 0,
                    MaxAge = 0,
                    EmployeeStatusId = 1
                }).ToList()
            };
        }
        else
        {
            model = new SlabMasterModel
            {
                ShortName = request.ShortName.Trim(),
                Name = request.ShortName.Trim(),
                SlabType = MapSlabTypeFromId(request.SlabTypeId),
                Month1 = "JAN",
                Month2 = "DEC",
                Purpose = "PT",
                SlabDetails = request.Ranges.Select(range => new SlabMasterDetailModel
                {
                    Lower = range.Lower,
                    Higher = range.Upper,
                    PAge = 0,
                    Value = range.Value,
                    Gender = request.Gender ?? string.Empty,
                    MinAge = 0,
                    MaxAge = 0,
                    EmployeeStatusId = 1
                }).ToList()
            };
        }

        var savedId = await _slabRepository.SaveAsync(model, cancellationToken);
        _logger.LogInformation("Saved slab {ShortName} with {RangeCount} ranges.", model.ShortName, model.SlabDetails.Count);
        return savedId;
    }

    private static SlabMasterModel MapFormModel(SlabDto dto)
    {
        return new SlabMasterModel
        {
            Id = dto.Id,
            PTLocationId = dto.PTLocationId,
            Name = dto.Name.Trim(),
            ShortName = dto.ShortName.Trim(),
            SlabType = dto.SlabType.Trim(),
            Month1 = dto.Month1.Trim(),
            Month2 = dto.Month2.Trim(),
            Purpose = dto.Purpose.Trim(),
            SlabDetails = dto.SlabDetails.Select(detail => new SlabMasterDetailModel
            {
                Id = detail.Id,
                SlabId = detail.SlabId,
                Lower = detail.Lower,
                Higher = detail.Higher,
                PAge = detail.PAge,
                Value = detail.Value,
                Gender = detail.Gender ?? string.Empty,
                MinAge = detail.MinAge,
                MaxAge = detail.MaxAge,
                EmployeeStatusId = detail.EmployeeStatusId,
                IsToBeDeleted = detail.IsToBeDeleted
            }).ToList()
        };
    }

    private static SlabDetailDto MapDetailDto(SlabMasterDetailModel model)
    {
        return new SlabDetailDto
        {
            Id = model.Id,
            SlabId = model.SlabId,
            Lower = model.Lower,
            Higher = model.Higher,
            PAge = model.PAge,
            Value = model.Value,
            Gender = model.Gender,
            MinAge = model.MinAge,
            MaxAge = model.MaxAge,
            EmployeeStatusId = model.EmployeeStatusId,
            IsToBeDeleted = model.IsToBeDeleted
        };
    }

    private static SlabSearchDto MapSearchDto(SlabSearchModel model)
    {
        return new SlabSearchDto
        {
            Id = model.Id,
            PTLocationId = model.PTLocationId,
            Name = model.Name,
            ShortName = model.ShortName,
            SlabType = model.SlabType,
            Month1 = model.Month1,
            Month2 = model.Month2,
            Purpose = model.Purpose
        };
    }

    private static List<SelectListItem> ToSelectList(IEnumerable<LookupItemModel> items)
    {
        return items
            .Select(item => new SelectListItem
            {
                Value = item.Id.ToString(),
                Text = item.Name
            })
            .ToList();
    }

    private static List<SelectListItem> BuildLegacySlabTypeList()
    {
        return
        [
            new SelectListItem { Value = "M", Text = "Monthly" },
            new SelectListItem { Value = "H", Text = "Half-Yearly" },
            new SelectListItem { Value = "A", Text = "Annual" }
        ];
    }

    private static List<SelectListItem> BuildMonthList()
    {
        return
        [
            new SelectListItem { Value = "JANUARY", Text = "January" },
            new SelectListItem { Value = "FEBRUARY", Text = "February" },
            new SelectListItem { Value = "MARCH", Text = "March" },
            new SelectListItem { Value = "APRIL", Text = "April" },
            new SelectListItem { Value = "MAY", Text = "May" },
            new SelectListItem { Value = "JUNE", Text = "June" },
            new SelectListItem { Value = "JULY", Text = "July" },
            new SelectListItem { Value = "AUGUST", Text = "August" },
            new SelectListItem { Value = "SEPTEMBER", Text = "September" },
            new SelectListItem { Value = "OCTOBER", Text = "October" },
            new SelectListItem { Value = "NOVEMBER", Text = "November" },
            new SelectListItem { Value = "DECEMBER", Text = "December" }
        ];
    }

    private static List<SelectListItem> BuildPurposeList()
    {
        return
        [
            new SelectListItem { Value = "P", Text = "Professional Tax" }
        ];
    }

    private static List<SelectListItem> BuildEmployeeStatusList()
    {
        return
        [
            new SelectListItem { Value = "1", Text = "LIVE" },
            new SelectListItem { Value = "2", Text = "ACTIVE" }
        ];
    }

    private static string ResolveGender(IEnumerable<SlabMasterDetailModel> details)
    {
        var distinct = details
            .Select(detail => detail.Gender?.Trim() ?? string.Empty)
            .Where(gender => !string.IsNullOrWhiteSpace(gender))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return distinct.Count == 1 ? distinct[0] : string.Empty;
    }

    private static int MapSlabTypeToId(string slabType)
    {
        return slabType?.Trim().ToUpperInvariant() switch
        {
            "M" => 1,
            "H" => 2,
            "A" => 3,
            _ => 0
        };
    }

    private static string MapSlabTypeFromId(int slabTypeId)
    {
        return slabTypeId switch
        {
            1 => "M",
            2 => "H",
            3 => "A",
            _ => "M"
        };
    }
}
