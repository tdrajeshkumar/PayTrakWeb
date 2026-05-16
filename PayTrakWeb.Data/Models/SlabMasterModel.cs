namespace PayTrakWeb.Data.Models
{
    public class SlabMasterModel
    {
        public int Id { get; set; }
        public int PTLocationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string SlabType { get; set; } = string.Empty;
        public string Month1 { get; set; } = string.Empty;
        public string Month2 { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public List<SlabMasterDetailModel> SlabDetails { get; set; } = [];
    }

    public class SlabMasterDetailModel
    {
        public int Id { get; set; }
        public int SlabId { get; set; }
        public decimal Lower { get; set; }
        public decimal Higher { get; set; }
        public decimal PAge { get; set; }
        public decimal Value { get; set; }
        public string Gender { get; set; } = string.Empty;
        public decimal MinAge { get; set; }
        public decimal MaxAge { get; set; }
        public int EmployeeStatusId { get; set; }
        public bool IsToBeDeleted { get; set; }
    }
}
