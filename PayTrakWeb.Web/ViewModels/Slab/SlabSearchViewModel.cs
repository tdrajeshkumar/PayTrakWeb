namespace PayTrakWeb.ViewModels.Slab
{
    public class SlabSearchViewModel
    {
        public int Id { get; set; }

        public int PTLocationId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ShortName { get; set; } = string.Empty;

        public string SlabType { get; set; } = string.Empty;

        public string Month1 { get; set; } = string.Empty;

        public string Month2 { get; set; } = string.Empty;

        public string Purpose { get; set; } = string.Empty;
    }
}
