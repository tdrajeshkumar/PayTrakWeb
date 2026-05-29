namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TaxAdjustmentImportUploadResultDto
{
    public Guid SessionId { get; set; }

    public Guid WorkbookVersionId { get; set; }

    public int VersionNumber { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string StoredFilePath { get; set; } = string.Empty;
}
