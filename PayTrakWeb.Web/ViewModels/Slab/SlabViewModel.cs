using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PayTrakWeb.ViewModels.Slab
{
    public class SlabViewModel
    {
        public int Id { get; set; }

        public string SearchText { get; set; } = string.Empty;

        [Required(ErrorMessage = "PT Location required")]
        public int PTLocationId { get; set; }

        [Required(ErrorMessage = "Description required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Short Name required")]
        public string ShortName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slab Type required")]
        public string SlabType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Month1 required")]
        public string Month1 { get; set; } = string.Empty;

        [Required(ErrorMessage = "Month2 required")]
        public string Month2 { get; set; } = string.Empty;

        [Required(ErrorMessage = "Purpose required")]
        public string Purpose { get; set; } = string.Empty;

        public List<SelectListItem> PTLocations { get; set; } = [];

        public List<SelectListItem> SlabTypes { get; set; } = [];

        public List<SelectListItem> Months { get; set; } = [];

        public List<SelectListItem> PurposeList { get; set; } = [];

        public List<SelectListItem> EmployeeStatuses { get; set; } = [];

        public List<SlabDetailViewModel> SlabDetails { get; set; } = [];

        public List<SlabSearchViewModel> ExistingRecords { get; set; } = [];
    }
}
