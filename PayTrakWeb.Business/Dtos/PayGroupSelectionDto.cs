namespace PayTrakWeb.Business.Dtos;

public sealed class PayGroupSelectionDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool Selected { get; set; }
}
