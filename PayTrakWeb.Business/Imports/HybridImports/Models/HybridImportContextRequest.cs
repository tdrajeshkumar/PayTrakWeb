using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridImportContextRequest
{
    public string ImportType { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime? WageDateFrom { get; set; }

    public DateTime? WageDateTo { get; set; }

    public ChangeMode ChangeMode { get; set; } = ChangeMode.Insert;
}
