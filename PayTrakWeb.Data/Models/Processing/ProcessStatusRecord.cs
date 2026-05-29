namespace PayTrakWeb.Data.Models.Processing;

public sealed class ProcessStatusRecord
{
    public int TimeId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public string StatusState { get; set; } = "Unknown";
    public string StatusMessage { get; set; } = string.Empty;
}
