using System.IO.Compression;
using PayTrakWeb.Business.Execution.Communication.Enums;
using PayTrakWeb.Business.Execution.Communication.Models;
using PayTrakWeb.Business.Execution.Communication.Services;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Operational.Services;
using PayTrakWeb.Business.Execution.Output.Services;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models;

namespace PayTrakWeb.ParityTests.Communication;

public sealed class EmployeeCommunicationWorkspaceServiceParityTests
{
    [Fact]
    public async Task Create_distribution_package_contains_selected_employee_attachments_and_manifest()
    {
        var service = new EmployeeCommunicationWorkspaceService(
            new StubEmployeeRepository(
            [
                Recipient("EMP001", "Anita Rao", "anita@example.com", 1),
                Recipient("EMP014", "Rahul Iyer", "rahul@example.com", 1),
                Recipient("EMP155", "Meera Nair", "meera@example.com", 1)
            ]),
            new StubOperationalContextService(),
            new DocumentExecutionService());

        var package = await service.CreateDistributionPackageAsync(new EmployeeCommunicationWorkspaceRequest
        {
            PayGroupId = 1,
            WageMonth = 5,
            WageYear = 2026,
            DocumentType = EmployeeCommunicationDocumentType.Payslip,
            MessageMode = EmployeeCommunicationMessageMode.EmployeeWise,
            Subject = "Payslip dispatch",
            Body = "Please review attached payslip.",
            EmployeeCodes = ["EMP001", "EMP155"],
            OwnerId = "parity-user"
        });

        Assert.Equal(2, package.RecipientCount);
        using var archive = new ZipArchive(new MemoryStream(package.Content), ZipArchiveMode.Read);
        Assert.NotNull(archive.GetEntry("EMP001-payslip.pdf"));
        Assert.NotNull(archive.GetEntry("EMP155-payslip.pdf"));
        Assert.Null(archive.GetEntry("EMP014-payslip.pdf"));

        var manifest = archive.GetEntry("mail-distribution-manifest.txt");
        Assert.NotNull(manifest);
        using var reader = new StreamReader(manifest!.Open());
        var text = await reader.ReadToEndAsync();
        Assert.Contains("Payslip dispatch", text, StringComparison.Ordinal);
        Assert.Contains("EMP001 | Anita Rao | anita@example.com", text, StringComparison.Ordinal);
        Assert.Contains("EMP155 | Meera Nair | meera@example.com", text, StringComparison.Ordinal);
    }

    private static EmployeeCommunicationRecipientModel Recipient(string code, string name, string email, int payGroupId)
    {
        return new EmployeeCommunicationRecipientModel
        {
            Id = payGroupId,
            EmployeeCode = code,
            EmployeeName = name,
            Email = email,
            PayGroupId = payGroupId
        };
    }

    private sealed class StubOperationalContextService : IOperationalContextService
    {
        private readonly OperationalExecutionResolver _resolver = new();

        public Task<OperationalContextResolutionResult> ResolveAsync(
            OperationalContextRequest request,
            CancellationToken cancellationToken = default)
        {
            var context = new OperationalContext
            {
                WorkspaceName = request.WorkspaceName,
                PayGroupId = request.PayGroupId,
                WagePeriod = new WagePeriodContext
                {
                    FromDate = new DateTime(request.Year ?? 2026, 5, 1),
                    ToDate = new DateTime(request.Year ?? 2026, 5, 31),
                    MonthCode = request.MonthCode,
                    Year = request.Year
                },
                EmployeeSelection = new EmployeeSelectionContext
                {
                    SelectionMode = request.SelectionMode,
                    EmployeeCodes = request.EmployeeCodes,
                    ActiveState = request.ActiveState
                },
                ExecutionMode = request.ExecutionMode
            };

            return Task.FromResult(new OperationalContextResolutionResult
            {
                Context = context,
                Definition = _resolver.Resolve(context)
            });
        }
    }

    private sealed class StubEmployeeRepository : IEmployeeRepository
    {
        private readonly IReadOnlyList<EmployeeCommunicationRecipientModel> _recipients;

        public StubEmployeeRepository(IReadOnlyList<EmployeeCommunicationRecipientModel> recipients)
        {
            _recipients = recipients;
        }

        public Task<IReadOnlyList<EmployeeGridModel>> GetAllAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task<IReadOnlyList<EmployeeCommunicationRecipientModel>> GetCommunicationRecipientsAsync(int? payGroupId, CancellationToken cancellationToken = default)
        {
            var items = payGroupId.HasValue
                ? _recipients.Where(item => item.PayGroupId == payGroupId.Value).ToList()
                : _recipients.ToList();
            return Task.FromResult<IReadOnlyList<EmployeeCommunicationRecipientModel>>(items);
        }

        public Task<EmployeeModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task<EmployeeModel?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task<EmployeeLookupModel> GetEmployeeMasterLookupsAsync(CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task<bool> EmployeeCodeExistsAsync(string employeeCode, int currentEmployeeId, CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task<int> SaveAsync(EmployeeModel model, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }
}
