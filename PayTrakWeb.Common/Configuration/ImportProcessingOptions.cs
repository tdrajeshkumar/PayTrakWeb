namespace PayTrakWeb.Common.Configuration;

public sealed class ImportProcessingOptions
{
    public const string SectionName = "ImportProcessing";

    public int MaxImportRows { get; set; } = 25000;

    public long MaxUploadFileBytes { get; set; } = 10 * 1024 * 1024;

    public int ExpiredSessionRetentionHours { get; set; } = 24;
}
