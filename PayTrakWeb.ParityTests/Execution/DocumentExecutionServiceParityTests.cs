using System.IO.Compression;
using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Execution.Models;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Output.Enums;
using PayTrakWeb.Business.Execution.Output.Models;
using PayTrakWeb.Business.Execution.Output.Services;

namespace PayTrakWeb.ParityTests.Execution;

public sealed class DocumentExecutionServiceParityTests
{
    [Fact]
    public async Task Execute_html_preview_returns_preview_markup()
    {
        var service = new DocumentExecutionService();

        var result = await service.ExecuteAsync(BuildRequest(
            renderFormat: DocumentRenderFormat.Html,
            deliveryKind: DocumentDeliveryKind.Preview));

        Assert.Equal(DocumentRenderFormat.Html, result.RenderFormat);
        Assert.Equal("text/html; charset=utf-8", result.ContentType);
        Assert.NotNull(result.PreviewHtml);
        Assert.Contains("Parity Payslip", result.PreviewHtml, StringComparison.Ordinal);
        Assert.Contains("EMP001", result.PreviewHtml, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(DocumentRenderFormat.Pdf, ".pdf", "application/pdf")]
    [InlineData(DocumentRenderFormat.Excel, ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    public async Task Execute_download_formats_return_expected_artifacts(
        DocumentRenderFormat format,
        string extension,
        string contentType)
    {
        var service = new DocumentExecutionService();

        var result = await service.ExecuteAsync(BuildRequest(
            renderFormat: format,
            deliveryKind: DocumentDeliveryKind.Download));

        Assert.Equal(format, result.RenderFormat);
        Assert.Equal(contentType, result.ContentType);
        Assert.EndsWith(extension, result.FileName, StringComparison.OrdinalIgnoreCase);
        Assert.NotEmpty(result.Content);
    }

    [Fact]
    public async Task Create_package_contains_all_rendered_items()
    {
        var service = new DocumentExecutionService();
        var pdf = await service.ExecuteAsync(BuildRequest(
            renderFormat: DocumentRenderFormat.Pdf,
            deliveryKind: DocumentDeliveryKind.Download,
            baseFileName: "payslip-parity"));
        var excel = await service.ExecuteAsync(BuildRequest(
            renderFormat: DocumentRenderFormat.Excel,
            deliveryKind: DocumentDeliveryKind.Download,
            baseFileName: "taxsheet-parity"));

        var package = await service.CreatePackageAsync(new DocumentPackageRequest
        {
            PackageFileName = "parity-suite.zip",
            Items = [pdf, excel]
        });

        Assert.Equal("application/zip", package.ContentType);
        Assert.EndsWith(".zip", package.FileName, StringComparison.OrdinalIgnoreCase);

        using var archive = new ZipArchive(new MemoryStream(package.Content), ZipArchiveMode.Read);
        Assert.NotNull(archive.GetEntry(pdf.FileName));
        Assert.NotNull(archive.GetEntry(excel.FileName));
    }

    private static DocumentExecutionRequest BuildRequest(
        DocumentRenderFormat renderFormat,
        DocumentDeliveryKind deliveryKind,
        string baseFileName = "parity-payslip")
    {
        return new DocumentExecutionRequest
        {
            Context = new OperationalContext
            {
                WorkspaceName = "payslip",
                PayGroupId = 7,
                WagePeriod = new WagePeriodContext
                {
                    FromDate = new DateTime(2026, 5, 1),
                    ToDate = new DateTime(2026, 5, 31)
                },
                EmployeeSelection = new EmployeeSelectionContext
                {
                    SelectionMode = "Selection",
                    EmployeeCodes = ["EMP001"]
                },
                ExecutionMode = OperationalExecutionMode.View,
                Ownership = new SessionOwnershipContext
                {
                    OwnerId = "parity-user"
                }
            },
            Definition = new OperationalExecutionDefinition
            {
                ExecutionKey = "payslip:View",
                WorkspaceName = "payslip",
                ExecutionMode = OperationalExecutionMode.View,
                Renderer = "ArtifactRenderer",
                DistributionStrategy = "Download",
                ExportStrategy = "DirectDownload",
                SessionScope = SessionScope.User
            },
            Title = "Parity Payslip",
            BaseFileName = baseFileName,
            DeliveryKind = deliveryKind,
            RenderFormat = renderFormat,
            Columns =
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "NetPay", HeaderText = "Net Pay", DisplayOrder = 3 }
            ],
            Rows =
            [
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["EmployeeCode"] = "EMP001",
                    ["EmployeeName"] = "Anita Rao",
                    ["NetPay"] = "64220.00"
                }
            ],
            Metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Workflow"] = "Phase11"
            }
        };
    }
}
