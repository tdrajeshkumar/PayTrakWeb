using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Business.Dtos;

public sealed class SlabDto
{
    public int Id { get; set; }
    public int PTLocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SearchText { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string SlabType { get; set; } = string.Empty;
    public string Month1 { get; set; } = string.Empty;
    public string Month2 { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public int SlabTypeId { get; set; }
    public string Gender { get; set; } = string.Empty;
    public IReadOnlyList<SlabRangeDto> Ranges { get; set; } = [];
    public List<SlabDetailDto> SlabDetails { get; set; } = [];
    public List<SelectListItem> PTLocations { get; set; } = [];
    public List<SelectListItem> SlabTypes { get; set; } = [];
    public List<SelectListItem> Months { get; set; } = [];
    public List<SelectListItem> PurposeList { get; set; } = [];
    public List<SelectListItem> EmployeeStatuses { get; set; } = [];
    public List<SlabSearchDto> ExistingRecords { get; set; } = [];
}
