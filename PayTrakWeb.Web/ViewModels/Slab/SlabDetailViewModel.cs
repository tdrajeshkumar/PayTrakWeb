using System.ComponentModel.DataAnnotations;

namespace PayTrakWeb.ViewModels.Slab
{
    public class SlabDetailViewModel
    {
        public int Id { get; set; }

        public int SlabId { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Lower { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Higher { get; set; }

        public decimal PAge { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Value { get; set; }

        public string Gender { get; set; } = string.Empty;

        [Range(0, 150)]
        public decimal MinAge { get; set; }

        [Range(0, 150)]
        public decimal MaxAge { get; set; }

        public int EmployeeStatusId { get; set; }

        public bool IsToBeDeleted { get; set; }
    }
}
