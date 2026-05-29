using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Execution.Operational.Services;

public sealed class OperationalExecutionResolver : IOperationalExecutionResolver
{
    public OperationalExecutionDefinition Resolve(OperationalContext context)
    {
        if (string.IsNullOrWhiteSpace(context.WorkspaceName))
        {
            throw new AppException("Workspace name is required to resolve operational execution.");
        }

        var strategy = context.ExecutionMode switch
        {
            OperationalExecutionMode.View => ("GridPreviewRenderer", "None", "None"),
            OperationalExecutionMode.Export => ("ArtifactRenderer", "Download", "DirectDownload"),
            OperationalExecutionMode.Generate => ("ArtifactRenderer", "None", "PreviewOnly"),
            OperationalExecutionMode.Email => ("AttachmentRenderer", "EmailAttachment", "None"),
            OperationalExecutionMode.Print => ("PrintableRenderer", "Print", "None"),
            _ => throw new AppException($"Operational execution mode '{context.ExecutionMode}' is not supported.")
        };

        return new OperationalExecutionDefinition
        {
            ExecutionKey = $"{context.WorkspaceName}:{context.ExecutionMode}",
            SessionScope = context.ExecutionMode == OperationalExecutionMode.Email
                ? SessionScope.Background
                : SessionScope.User,
            WorkspaceName = context.WorkspaceName,
            ExecutionMode = context.ExecutionMode,
            Renderer = strategy.Item1,
            DistributionStrategy = strategy.Item2,
            ExportStrategy = strategy.Item3
        };
    }
}
