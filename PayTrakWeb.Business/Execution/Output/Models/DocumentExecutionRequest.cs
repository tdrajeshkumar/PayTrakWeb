using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Output.Enums;

namespace PayTrakWeb.Business.Execution.Output.Models;

public sealed class DocumentExecutionRequest
{
    public OperationalContext Context { get; init; } = new();

    public OperationalExecutionDefinition Definition { get; init; } = new();

    public string Title { get; init; } = string.Empty;

    public string BaseFileName { get; init; } = string.Empty;

    public DocumentDeliveryKind DeliveryKind { get; init; } = DocumentDeliveryKind.Preview;

    public DocumentRenderFormat RenderFormat { get; init; } = DocumentRenderFormat.Auto;

    public IReadOnlyList<DocumentExecutionColumn> Columns { get; init; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; init; } = [];

    public IReadOnlyDictionary<string, string> Metadata { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}
