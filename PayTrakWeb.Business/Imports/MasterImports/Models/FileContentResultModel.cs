namespace PayTrakWeb.Business.Imports.MasterImports.Models;

public sealed class FileContentResultModel
{
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = "text/plain";

    public byte[] Content { get; set; } = [];
}
