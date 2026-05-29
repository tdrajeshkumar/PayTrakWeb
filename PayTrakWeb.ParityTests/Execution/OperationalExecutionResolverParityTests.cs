using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Operational.Services;

namespace PayTrakWeb.ParityTests.Execution;

public sealed class OperationalExecutionResolverParityTests
{
    public static TheoryData<OperationalExecutionMode, string, string, string, SessionScope> Cases => new()
    {
        { OperationalExecutionMode.View, "GridPreviewRenderer", "None", "None", SessionScope.User },
        { OperationalExecutionMode.Export, "ArtifactRenderer", "Download", "DirectDownload", SessionScope.User },
        { OperationalExecutionMode.Generate, "ArtifactRenderer", "None", "PreviewOnly", SessionScope.User },
        { OperationalExecutionMode.Email, "AttachmentRenderer", "EmailAttachment", "None", SessionScope.Background },
        { OperationalExecutionMode.Print, "PrintableRenderer", "Print", "None", SessionScope.User }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Resolve_maps_operational_modes_to_expected_execution_definition(
        OperationalExecutionMode mode,
        string renderer,
        string distributionStrategy,
        string exportStrategy,
        SessionScope sessionScope)
    {
        var resolver = new OperationalExecutionResolver();
        var context = new OperationalContext
        {
            WorkspaceName = "payslip",
            ExecutionMode = mode,
            Ownership = new SessionOwnershipContext
            {
                OwnerId = "parity-user",
                Scope = SessionScope.User
            }
        };

        var definition = resolver.Resolve(context);

        Assert.Equal($"payslip:{mode}", definition.ExecutionKey);
        Assert.Equal("payslip", definition.WorkspaceName);
        Assert.Equal(mode, definition.ExecutionMode);
        Assert.Equal(renderer, definition.Renderer);
        Assert.Equal(distributionStrategy, definition.DistributionStrategy);
        Assert.Equal(exportStrategy, definition.ExportStrategy);
        Assert.Equal(sessionScope, definition.SessionScope);
    }
}
