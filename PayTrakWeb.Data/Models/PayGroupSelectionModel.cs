namespace PayTrakWeb.Data.Models;

public sealed class PayGroupSelectionModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool Selected { get; set; }
}
