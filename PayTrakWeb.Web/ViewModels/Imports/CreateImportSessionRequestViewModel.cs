namespace PayTrakWeb.Web.ViewModels.Imports;

public sealed class CreateImportSessionRequestViewModel
{
    public string ImportType { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }
}
