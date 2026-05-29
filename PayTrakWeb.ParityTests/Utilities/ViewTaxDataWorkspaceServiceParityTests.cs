using System.Data;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Business.Services;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.ParityTests.Utilities;

public sealed class ViewTaxDataWorkspaceServiceParityTests
{
    [Fact]
    public async Task LoadEmployees_uses_active_state_only_for_employee_discovery()
    {
        var repository = new StubViewTaxDataRepository();
        var employeeLookup = new StubEmployeeLookupService();
        var service = new ViewTaxDataWorkspaceService(repository, employeeLookup);

        var activeEmployees = await service.LoadEmployeesAsync(7, showInactive: false);
        var inactiveEmployees = await service.LoadEmployeesAsync(7, showInactive: true);

        Assert.Single(activeEmployees);
        Assert.Equal("A001", activeEmployees[0].EmployeeCode);
        Assert.Single(inactiveEmployees);
        Assert.Equal("I001", inactiveEmployees[0].EmployeeCode);
    }

    [Fact]
    public async Task LoadSharedGrid_allows_inactive_employee_retrieval_when_employee_exists()
    {
        var repository = new StubViewTaxDataRepository();
        var employeeLookup = new StubEmployeeLookupService();
        var service = new ViewTaxDataWorkspaceService(repository, employeeLookup);

        var result = await service.LoadSharedGridAsync(7, "I001", 2, 2026);

        Assert.Equal("I001", result.EmployeeCode);
        Assert.Equal("Inactive Employee", result.EmployeeName);
        Assert.Single(result.Rows);
        Assert.Equal("HRA", result.Rows[0].ShortName);
        Assert.False(employeeLookup.LastActiveOnly);
    }

    private sealed class StubViewTaxDataRepository : IViewTaxDataRepository
    {
        public Task<IReadOnlyList<ViewTaxDataEmployeeRecord>> GetEmployeesAsync(int payGroupId, bool showInactive, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<ViewTaxDataEmployeeRecord> rows = showInactive
                ? [new ViewTaxDataEmployeeRecord { Id = 2, EmployeeCode = "I001", EmployeeName = "Inactive Employee" }]
                : [new ViewTaxDataEmployeeRecord { Id = 1, EmployeeCode = "A001", EmployeeName = "Active Employee" }];

            return Task.FromResult(rows);
        }

        public Task<DataTable> GetSharedTaxDataAsync(string employeeCode, int wageYear, string wageMonthCode, CancellationToken cancellationToken = default)
        {
            var table = new DataTable();
            table.Columns.Add("ShortName", typeof(string));
            table.Columns.Add("DESC", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            table.Rows.Add("HRA", "House Rent Allowance", 1200m);
            return Task.FromResult(table);
        }
    }

    private sealed class StubEmployeeLookupService : IEmployeeLookupService
    {
        public bool LastActiveOnly { get; private set; } = true;

        public Task<IReadOnlyList<EmployeeLookupDto>> SearchAsync(int payGroupId, string? searchText = null, bool activeOnly = true, CancellationToken cancellationToken = default)
        {
            LastActiveOnly = activeOnly;
            IReadOnlyList<EmployeeLookupDto> rows =
            [
                new EmployeeLookupDto { Id = 1, EmployeeCode = "A001", EmployeeName = "Active Employee" },
                new EmployeeLookupDto { Id = 2, EmployeeCode = "I001", EmployeeName = "Inactive Employee" }
            ];

            return Task.FromResult(rows);
        }

        public Task<EmployeeLookupDto?> GetByCodeAsync(int payGroupId, string employeeCode, bool activeOnly = true, CancellationToken cancellationToken = default)
        {
            LastActiveOnly = activeOnly;
            EmployeeLookupDto? employee = employeeCode switch
            {
                "A001" => new EmployeeLookupDto { Id = 1, EmployeeCode = "A001", EmployeeName = "Active Employee" },
                "I001" => new EmployeeLookupDto { Id = 2, EmployeeCode = "I001", EmployeeName = "Inactive Employee" },
                _ => null
            };

            return Task.FromResult(employee);
        }
    }
}
