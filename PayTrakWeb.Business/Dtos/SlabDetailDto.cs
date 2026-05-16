namespace PayTrakWeb.Business.Dtos;

public sealed class SlabDetailDto
{
    public int Id { get; set; }
    public int SlabId { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public int SlabTypeId { get; set; }
    public IReadOnlyList<SlabRangeDto> Ranges { get; set; } = [];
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
