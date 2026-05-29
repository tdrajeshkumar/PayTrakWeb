using System.Text;
using PayTrakWeb.Business.Execution.Communication.Abstractions;
using PayTrakWeb.Business.Execution.Communication.Enums;
using PayTrakWeb.Business.Execution.Communication.Models;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Output.Abstractions;
using PayTrakWeb.Business.Execution.Output.Enums;
using PayTrakWeb.Business.Execution.Output.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;

namespace PayTrakWeb.Business.Execution.Communication.Services;

public sealed class EmployeeCommunicationWorkspaceService : IEmployeeCommunicationWorkspaceService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IOperationalContextService _operationalContextService;
    private readonly IDocumentExecutionService _documentExecutionService;

    public EmployeeCommunicationWorkspaceService(
        IEmployeeRepository employeeRepository,
        IOperationalContextService operationalContextService,
        IDocumentExecutionService documentExecutionService)
    {
        _employeeRepository = employeeRepository;
        _operationalContextService = operationalContextService;
        _documentExecutionService = documentExecutionService;
    }

    public async Task<EmployeeCommunicationWorkspaceContext> BuildContextAsync(
        EmployeeCommunicationWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var recipients = await LoadRecipientsAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
        var selectedCodes = request.EmployeeCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var resolved = await _operationalContextService.ResolveAsync(new OperationalContextRequest
        {
            WorkspaceName = "mail-employees",
            PayGroupId = request.PayGroupId,
            MonthCode = NormalizeMonthCode(request.WageMonth),
            Year = request.WageYear,
            SelectionMode = string.IsNullOrWhiteSpace(request.SelectionMode) ? "Selection" : request.SelectionMode,
            EmployeeCodes = selectedCodes,
            ActiveState = "Active",
            ExecutionMode = OperationalExecutionMode.Email,
            OwnerId = request.OwnerId,
            OwnershipKey = $"mail-employees:{request.PayGroupId}:{request.WageMonth}:{request.WageYear}:{request.DocumentType}"
        }, cancellationToken).ConfigureAwait(false);

        return new EmployeeCommunicationWorkspaceContext
        {
            Context = resolved.Context,
            Definition = resolved.Definition,
            Recipients = recipients
        };
    }

    public async Task<EmployeeCommunicationDistributionPackage> CreateDistributionPackageAsync(
        EmployeeCommunicationWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var context = await BuildContextAsync(request, cancellationToken).ConfigureAwait(false);
        var recipients = FilterRecipients(context.Recipients, context.Context.EmployeeSelection.EmployeeCodes);
        if (recipients.Count == 0)
        {
            throw new AppException("Select at least one employee with a valid email address.");
        }

        var items = new List<DocumentExecutionResult>();
        foreach (var recipient in recipients)
        {
            var documentRequest = BuildDocumentRequest(request, context, recipient);
            var result = await _documentExecutionService.ExecuteAsync(documentRequest, cancellationToken).ConfigureAwait(false);
            items.Add(result);
        }

        items.Add(BuildManifest(request, context, recipients, items));
        var package = await _documentExecutionService.CreatePackageAsync(new DocumentPackageRequest
        {
            PackageFileName = $"mail-employees-{request.WageYear}-{request.WageMonth:00}.zip",
            Items = items
        }, cancellationToken).ConfigureAwait(false);

        return new EmployeeCommunicationDistributionPackage
        {
            FileName = package.FileName,
            ContentType = package.ContentType,
            Content = package.Content,
            RecipientCount = recipients.Count
        };
    }

    private async Task<IReadOnlyList<EmployeeCommunicationRecipient>> LoadRecipientsAsync(int? payGroupId, CancellationToken cancellationToken)
    {
        var recipients = await _employeeRepository.GetCommunicationRecipientsAsync(payGroupId, cancellationToken).ConfigureAwait(false);
        return recipients.Select(item => new EmployeeCommunicationRecipient
        {
            Id = item.Id,
            EmployeeCode = item.EmployeeCode,
            EmployeeName = item.EmployeeName,
            Email = item.Email,
            PayGroupId = item.PayGroupId
        }).ToList();
    }

    private static IReadOnlyList<EmployeeCommunicationRecipient> FilterRecipients(
        IReadOnlyList<EmployeeCommunicationRecipient> recipients,
        IReadOnlyList<string> selectedCodes)
    {
        if (selectedCodes.Count == 0)
        {
            return recipients.Take(25).ToList();
        }

        var selected = new HashSet<string>(selectedCodes, StringComparer.OrdinalIgnoreCase);
        return recipients.Where(item => selected.Contains(item.EmployeeCode)).ToList();
    }

    private static DocumentExecutionRequest BuildDocumentRequest(
        EmployeeCommunicationWorkspaceRequest request,
        EmployeeCommunicationWorkspaceContext context,
        EmployeeCommunicationRecipient recipient)
    {
        return new DocumentExecutionRequest
        {
            Context = context.Context,
            Definition = context.Definition,
            Title = $"{GetDocumentTitle(request.DocumentType)} - {recipient.EmployeeCode}",
            BaseFileName = $"{recipient.EmployeeCode}-{GetDocumentSlug(request.DocumentType)}",
            DeliveryKind = DocumentDeliveryKind.Attachment,
            RenderFormat = DocumentRenderFormat.Pdf,
            Columns = BuildColumns(request.DocumentType),
            Rows = BuildRows(request.DocumentType, recipient),
            Metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Recipient"] = recipient.Email,
                ["Employee"] = $"{recipient.EmployeeCode} - {recipient.EmployeeName}",
                ["MessageMode"] = request.MessageMode.ToString(),
                ["Subject"] = string.IsNullOrWhiteSpace(request.Subject) ? BuildDefaultSubject(request.DocumentType, request.WageMonth, request.WageYear) : request.Subject
            }
        };
    }

    private static DocumentExecutionResult BuildManifest(
        EmployeeCommunicationWorkspaceRequest request,
        EmployeeCommunicationWorkspaceContext context,
        IReadOnlyList<EmployeeCommunicationRecipient> recipients,
        IReadOnlyList<DocumentExecutionResult> items)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Mail Employees Distribution Package");
        builder.AppendLine($"Document Type: {request.DocumentType}");
        builder.AppendLine($"Message Mode: {request.MessageMode}");
        builder.AppendLine($"Selection Mode: {context.Context.EmployeeSelection.SelectionMode}");
        builder.AppendLine($"Period: {request.WageMonth:00}/{request.WageYear}");
        builder.AppendLine($"Subject: {(string.IsNullOrWhiteSpace(request.Subject) ? BuildDefaultSubject(request.DocumentType, request.WageMonth, request.WageYear) : request.Subject)}");
        builder.AppendLine("Body:");
        builder.AppendLine(string.IsNullOrWhiteSpace(request.Body)
            ? BuildDefaultBody(request.DocumentType, request.WageMonth, request.WageYear)
            : request.Body);
        builder.AppendLine();
        builder.AppendLine("Recipients:");
        foreach (var recipient in recipients)
        {
            builder.AppendLine($"- {recipient.EmployeeCode} | {recipient.EmployeeName} | {recipient.Email}");
        }

        builder.AppendLine();
        builder.AppendLine("Attachments:");
        foreach (var item in items)
        {
            builder.AppendLine($"- {item.FileName}");
        }

        return new DocumentExecutionResult
        {
            FileName = "mail-distribution-manifest.txt",
            ContentType = "text/plain; charset=utf-8",
            Content = Encoding.UTF8.GetBytes(builder.ToString()),
            RenderFormat = DocumentRenderFormat.Html,
            DeliveryKind = DocumentDeliveryKind.Download
        };
    }

    private static IReadOnlyList<DocumentExecutionColumn> BuildColumns(EmployeeCommunicationDocumentType documentType)
    {
        return documentType switch
        {
            EmployeeCommunicationDocumentType.Taxsheet =>
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "TaxYear", HeaderText = "Financial Year", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "Amount", HeaderText = "Amount", DisplayOrder = 4 }
            ],
            EmployeeCommunicationDocumentType.Form16 =>
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "PanNo", HeaderText = "PAN", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "Status", HeaderText = "Status", DisplayOrder = 4 }
            ],
            _ =>
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "GrossPay", HeaderText = "Gross Pay", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "NetPay", HeaderText = "Net Pay", DisplayOrder = 4 }
            ]
        };
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> BuildRows(
        EmployeeCommunicationDocumentType documentType,
        EmployeeCommunicationRecipient recipient)
    {
        return documentType switch
        {
            EmployeeCommunicationDocumentType.Taxsheet =>
            [
                Row(("EmployeeCode", recipient.EmployeeCode), ("EmployeeName", recipient.EmployeeName), ("TaxYear", "Current FY"), ("Amount", "84,250.00"))
            ],
            EmployeeCommunicationDocumentType.Form16 =>
            [
                Row(("EmployeeCode", recipient.EmployeeCode), ("EmployeeName", recipient.EmployeeName), ("PanNo", "ABCDE1234F"), ("Status", "Ready For Dispatch"))
            ],
            _ =>
            [
                Row(("EmployeeCode", recipient.EmployeeCode), ("EmployeeName", recipient.EmployeeName), ("GrossPay", "78,500.00"), ("NetPay", "64,220.00"))
            ]
        };
    }

    private static Dictionary<string, string> Row(params (string key, string value)[] cells)
    {
        return cells.ToDictionary(item => item.key, item => item.value, StringComparer.OrdinalIgnoreCase);
    }

    private static string GetDocumentTitle(EmployeeCommunicationDocumentType documentType)
    {
        return documentType switch
        {
            EmployeeCommunicationDocumentType.Taxsheet => "Taxsheet",
            EmployeeCommunicationDocumentType.Form16 => "Form16",
            _ => "Payslip"
        };
    }

    private static string GetDocumentSlug(EmployeeCommunicationDocumentType documentType)
    {
        return documentType switch
        {
            EmployeeCommunicationDocumentType.Taxsheet => "taxsheet",
            EmployeeCommunicationDocumentType.Form16 => "form16",
            _ => "payslip"
        };
    }

    private static string BuildDefaultSubject(EmployeeCommunicationDocumentType documentType, int wageMonth, int wageYear)
    {
        return $"{GetDocumentTitle(documentType)} for {wageMonth:00}/{wageYear}";
    }

    private static string BuildDefaultBody(EmployeeCommunicationDocumentType documentType, int wageMonth, int wageYear)
    {
        return $"Please find attached your {GetDocumentTitle(documentType)} for the payroll period {wageMonth:00}/{wageYear}.";
    }

    private static string? NormalizeMonthCode(int wageMonth)
    {
        if (wageMonth is < 1 or > 12)
        {
            return null;
        }

        return new DateTime(2000, wageMonth, 1).ToString("MMM").ToUpperInvariant();
    }
}
