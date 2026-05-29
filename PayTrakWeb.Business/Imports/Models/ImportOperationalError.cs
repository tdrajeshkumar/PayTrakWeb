using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Models;

public class ImportOperationalError
{
    public Guid SessionId { get; set; }

    public ImportFailureType FailureType { get; set; }

    public string Message { get; set; } = string.Empty;

    public bool IsRecoverable { get; set; }

    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
}
