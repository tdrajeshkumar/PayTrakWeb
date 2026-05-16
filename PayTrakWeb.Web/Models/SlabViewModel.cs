using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.Models;

public sealed class SlabViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Short Name")]
    public string ShortName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Slab Type")]
    public int SlabTypeId { get; set; }

    [Display(Name = "Gender")]
    public string Gender { get; set; } = string.Empty;

    public IReadOnlyList<SelectListItem> SlabTypeList { get; set; } = [];
    public IReadOnlyList<SelectListItem> GenderList { get; set; } = [];
    public string SearchText { get; set; } = string.Empty;
    public IReadOnlyList<SlabListItemViewModel> ExistingSlabs { get; set; } = [];
    public List<SlabRangeInputViewModel> Ranges { get; set; } = [];
}
