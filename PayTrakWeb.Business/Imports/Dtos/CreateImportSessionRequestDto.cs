using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.Dtos;

public sealed class CreateImportSessionRequestDto
{
    public string ImportType { get; set; } = string.Empty;

    public int? PayGroupId { get; set; }

    public DateTime? WageDateFrom { get; set; }

    public DateTime? WageDateTo { get; set; }

    public string UploadedBy { get; set; } = string.Empty;

    public ChangeMode ChangeMode { get; set; } = ChangeMode.Insert;

    public WorkflowFamily? WorkflowFamily { get; set; }

    public WorkspaceHostType? WorkspaceHostType { get; set; }
}
