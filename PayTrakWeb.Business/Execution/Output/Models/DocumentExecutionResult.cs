using PayTrakWeb.Business.Execution.Output.Enums;

namespace PayTrakWeb.Business.Execution.Output.Models;

public sealed class DocumentExecutionResult
{
    public string FileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public byte[] Content { get; init; } = [];

    public string? PreviewHtml { get; init; }

    public DocumentRenderFormat RenderFormat { get; init; }

    public DocumentDeliveryKind DeliveryKind { get; init; }
}
