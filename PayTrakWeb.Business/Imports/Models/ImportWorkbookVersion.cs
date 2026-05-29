namespace PayTrakWeb.Business.Imports.Models;

public sealed class ImportWorkbookVersion
{
    public Guid VersionId { get; set; } = Guid.NewGuid();

    public Guid SessionId { get; set; }

    public int VersionNumber { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string StoredFilePath { get; set; } = string.Empty;

    public string UploadedBy { get; set; } = string.Empty;

    public DateTime UploadedOn { get; set; } = DateTime.UtcNow;

    public bool IsCommittedVersion { get; set; }
}
