namespace PayTrakWeb.Common.Configuration;

public sealed class ImportStorageOptions
{
    public const string SectionName = "ImportStorage";

    public string RootPath { get; set; } = "App_Data\\imports";
}
