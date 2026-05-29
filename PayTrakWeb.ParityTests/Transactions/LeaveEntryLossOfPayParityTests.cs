using Microsoft.Extensions.Logging.Abstractions;
using PayTrakWeb.Business.Transactions.LeaveEntry.Models;
using PayTrakWeb.Business.Transactions.LeaveEntry.Services;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.ParityTests.Transactions;

public sealed class LeaveEntryLossOfPayParityTests
{
    [Fact]
    public async Task Save_lop_rejects_dates_outside_wage_period()
    {
        var repository = new StubLeaveEntryRepository
        {
            Lookup = BuildLookup(),
            PayGroupPeriod = BuildPeriod(),
            Employee = BuildEmployee(),
            HasOverlap = false
        };

        var service = new LeaveEntryWorkspaceService(repository, NullLogger<LeaveEntryWorkspaceService>.Instance);

        var error = await Assert.ThrowsAsync<AppException>(() => service.SaveAsync(new LeaveEntrySaveRequest
        {
            PayGroupId = 5,
            EmployeeCode = "EMP001",
            LeaveTypeId = 99,
            FromDate = new DateTime(2026, 4, 30),
            ToDate = new DateTime(2026, 5, 2),
            TotalDays = 2,
            UserName = "parity-user"
        }));

        Assert.Equal("Loss of pay dates must stay inside the selected pay group wage period.", error.Message);
    }

    [Fact]
    public async Task Save_lop_rejects_overlapping_entries()
    {
        var repository = new StubLeaveEntryRepository
        {
            Lookup = BuildLookup(),
            PayGroupPeriod = BuildPeriod(),
            Employee = BuildEmployee(),
            HasOverlap = true
        };

        var service = new LeaveEntryWorkspaceService(repository, NullLogger<LeaveEntryWorkspaceService>.Instance);

        var error = await Assert.ThrowsAsync<AppException>(() => service.SaveAsync(new LeaveEntrySaveRequest
        {
            PayGroupId = 5,
            EmployeeCode = "EMP001",
            LeaveTypeId = 99,
            FromDate = new DateTime(2026, 5, 10),
            ToDate = new DateTime(2026, 5, 12),
            TotalDays = 3,
            UserName = "parity-user"
        }));

        Assert.Equal("An overlapping loss of pay entry already exists for this employee and period.", error.Message);
    }

    [Fact]
    public async Task Save_lop_creates_entry_and_writes_audit()
    {
        var repository = new StubLeaveEntryRepository
        {
            Lookup = BuildLookup(),
            PayGroupPeriod = BuildPeriod(),
            Employee = BuildEmployee(),
            HasOverlap = false,
            InsertLossOfPayId = 145
        };

        var service = new LeaveEntryWorkspaceService(repository, NullLogger<LeaveEntryWorkspaceService>.Instance);

        var result = await service.SaveAsync(new LeaveEntrySaveRequest
        {
            PayGroupId = 5,
            EmployeeCode = "EMP001",
            LeaveTypeId = 99,
            FromDate = new DateTime(2026, 5, 10),
            ToDate = new DateTime(2026, 5, 12),
            TotalDays = 3,
            Reason = "Parity verification",
            UserName = "parity-user"
        });

        Assert.True(result.Success);
        Assert.Equal(145, result.Id);
        Assert.Equal(LeaveEntryMode.LossOfPay, result.Mode);
        Assert.Equal("Loss of pay entry saved. Payroll processing will consume this operational input.", result.Message);
        Assert.Single(repository.Audits);
        Assert.Equal("LossOfPayCreated", repository.Audits[0].ActionName);
        Assert.Equal("EMP001", repository.Audits[0].EmployeeCode);
    }

    private static LeaveEntryLookupRecord BuildLookup()
    {
        return new LeaveEntryLookupRecord
        {
            LeaveTypes =
            [
                new LeaveTypeRecord
                {
                    Id = 99,
                    Code = "LOP",
                    Name = "Loss Of Pay"
                }
            ]
        };
    }

    private static LeaveEntryPayGroupPeriodRecord BuildPeriod()
    {
        return new LeaveEntryPayGroupPeriodRecord
        {
            Exists = true,
            PayGroupId = 5,
            PayGroupName = "Monthly Payroll",
            PayGroupShortName = "MPAY",
            WageDateFrom = new DateTime(2026, 5, 1),
            WageDateTo = new DateTime(2026, 5, 31)
        };
    }

    private static LeaveEntryEmployeeRecord BuildEmployee()
    {
        return new LeaveEntryEmployeeRecord
        {
            Exists = true,
            EmployeeCode = "EMP001",
            EmployeeName = "Anita Rao",
            PayGroupId = 5
        };
    }

    private sealed class StubLeaveEntryRepository : ILeaveEntryRepository
    {
        public LeaveEntryLookupRecord Lookup { get; init; } = new();

        public LeaveEntryPayGroupPeriodRecord PayGroupPeriod { get; init; } = new();

        public LeaveEntryEmployeeRecord? Employee { get; init; }

        public bool HasOverlap { get; init; }

        public int InsertLossOfPayId { get; init; } = 101;

        public List<LeaveEntryAuditRecord> Audits { get; } = [];

        public Task<LeaveEntryLookupRecord> GetLookupsAsync(CancellationToken cancellationToken = default) => Task.FromResult(Lookup);

        public Task<LeaveEntryPayGroupPeriodRecord> GetPayGroupPeriodAsync(int payGroupId, CancellationToken cancellationToken = default) => Task.FromResult(PayGroupPeriod);

        public Task<LeaveEntryEmployeeRecord?> GetEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken = default) => Task.FromResult(Employee);

        public Task<IReadOnlyList<LeaveEntryRowRecord>> GetEntriesAsync(int payGroupId, string? employeeCode, int? leaveTypeId, DateTime wageDateFrom, DateTime wageDateTo, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<LeaveEntryRowRecord>>([]);

        public Task<bool> HasLossOfPayOverlapAsync(string employeeCode, int payGroupId, DateTime fromDate, DateTime toDate, int excludeId, CancellationToken cancellationToken = default)
            => Task.FromResult(HasOverlap);

        public Task<int> InsertStandardLeaveAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task UpdateStandardLeaveAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();

        public Task<int> InsertLossOfPayAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default) => Task.FromResult(InsertLossOfPayId);

        public Task UpdateLossOfPayAsync(LeaveEntrySaveRecord record, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task WriteAuditAsync(LeaveEntryAuditRecord record, CancellationToken cancellationToken = default)
        {
            Audits.Add(record);
            return Task.CompletedTask;
        }
    }
}
